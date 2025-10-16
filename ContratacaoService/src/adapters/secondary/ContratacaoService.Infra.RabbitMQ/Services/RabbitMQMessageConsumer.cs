using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ContratacaoService.Domain.Ports.Services;
using ContratacaoService.Infra.Messaging.Contracts;
using ContratacaoService.Infra.Messaging.Constants;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ContratacaoService.Infra.RabbitMQ.Services;

public class RabbitMQMessageConsumer : BackgroundService, IMessageConsumer
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQMessageConsumer> _logger;
    private readonly string _exchangeName = QueueNames.SegurosExchange;

    public RabbitMQMessageConsumer(IConfiguration configuration, ILogger<RabbitMQMessageConsumer> logger)
    {
        _logger = logger;
        
        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"],
            Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = configuration["RabbitMQ:UserName"],
            Password = configuration["RabbitMQ:Password"]
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Declarar exchange
        _channel.ExchangeDeclare(exchange: _exchangeName, type: ExchangeType.Topic, durable: true);
        
        // Declarar filas
        _channel.QueueDeclare(queue: "proposta.aprovada", durable: true, exclusive: false, autoDelete: false, arguments: null);
        _channel.QueueDeclare(queue: "proposta.rejeitada", durable: true, exclusive: false, autoDelete: false, arguments: null);
        
        // Fazer bind das filas ao exchange
        _channel.QueueBind(queue: "proposta.aprovada", exchange: _exchangeName, routingKey: "proposta.aprovada");
        _channel.QueueBind(queue: "proposta.rejeitada", exchange: _exchangeName, routingKey: "proposta.rejeitada");
        
        _logger.LogInformation("RabbitMQ Message Consumer inicializado");
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.ThrowIfCancellationRequested();

        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            var routingKey = ea.RoutingKey;

            _logger.LogInformation("Mensagem recebida: {RoutingKey} - {Message}", routingKey, message);

            try
            {
                var messageObj = JsonSerializer.Deserialize<JsonElement>(message);
                
                if (routingKey == "proposta.aprovada")
                {
                    await HandlePropostaAprovada(messageObj);
                }
                else if (routingKey == "proposta.rejeitada")
                {
                    await HandlePropostaRejeitada(messageObj);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar mensagem: {Message}", message);
            }

            _channel.BasicAck(ea.DeliveryTag, false);
        };

        _channel.BasicConsume(queue: "proposta.aprovada", autoAck: false, consumer: consumer);
        _channel.BasicConsume(queue: "proposta.rejeitada", autoAck: false, consumer: consumer);

        return Task.CompletedTask;
    }

    private async Task HandlePropostaAprovada(JsonElement message)
    {
        var propostaId = message.GetProperty("PropostaId").GetGuid();
        var numeroProposta = message.GetProperty("NumeroProposta").GetString();
        var nomeCliente = message.GetProperty("NomeCliente").GetString();
        
        _logger.LogInformation("Proposta aprovada recebida: {PropostaId} - {NumeroProposta} - {NomeCliente}", 
            propostaId, numeroProposta, nomeCliente);
        
        // Aqui você pode implementar lógica adicional, como notificações, etc.
        await Task.CompletedTask;
    }

    private async Task HandlePropostaRejeitada(JsonElement message)
    {
        var propostaId = message.GetProperty("PropostaId").GetGuid();
        var numeroProposta = message.GetProperty("NumeroProposta").GetString();
        var nomeCliente = message.GetProperty("NomeCliente").GetString();
        var motivoRejeicao = message.GetProperty("MotivoRejeicao").GetString();
        
        _logger.LogInformation("Proposta rejeitada recebida: {PropostaId} - {NumeroProposta} - {NomeCliente} - {Motivo}", 
            propostaId, numeroProposta, nomeCliente, motivoRejeicao);
        
        // Aqui você pode implementar lógica adicional, como notificações, etc.
        await Task.CompletedTask;
    }

    public void StartConsuming()
    {
        // Handled by BackgroundService
    }

    public void StopConsuming()
    {
        // Handled by BackgroundService
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
