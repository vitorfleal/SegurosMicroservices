using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using ContratacaoService.Domain.Ports.Services;
using ContratacaoService.Infra.Messaging.Contracts;
using ContratacaoService.Infra.Messaging.Constants;
using ContratacaoService.Application.Interfaces;
using ContratacaoService.Application.DTO;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ContratacaoService.Infra.RabbitMQ.Services;

public class RabbitMQMessageConsumer : BackgroundService, IMessageConsumer
{
    private IConnection? _connection;
    private IModel? _channel;
    private readonly ILogger<RabbitMQMessageConsumer> _logger;
    private readonly string _exchangeName = QueueNames.SegurosExchange;
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public RabbitMQMessageConsumer(IConfiguration configuration, ILogger<RabbitMQMessageConsumer> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _configuration = configuration;
        
        _logger.LogInformation("RabbitMQ Message Consumer inicializado");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Aguardar RabbitMQ estar disponível
        await WaitForRabbitMQ(stoppingToken);
        
        // Conectar ao RabbitMQ
        await ConnectToRabbitMQ();
        
        stoppingToken.ThrowIfCancellationRequested();

        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            var routingKey = ea.RoutingKey;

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
                else if (routingKey == "contratar.proposta")
                {
                    await HandleContratarProposta(messageObj, ea.BasicProperties);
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
        _channel.BasicConsume(queue: QueueNames.ContratarPropostaCommandQueue, autoAck: false, consumer: consumer);

        // Manter o serviço rodando
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }

    private async Task WaitForRabbitMQ(CancellationToken cancellationToken)
    {
        var maxRetries = 30;
        var retryCount = 0;
        
        while (retryCount < maxRetries && !cancellationToken.IsCancellationRequested)
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _configuration["RabbitMQ:HostName"],
                    Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
                    UserName = _configuration["RabbitMQ:UserName"],
                    Password = _configuration["RabbitMQ:Password"]
                };

                using var testConnection = factory.CreateConnection();
                _logger.LogInformation("RabbitMQ está disponível");
                return;
            }
            catch (Exception ex)
            {
                retryCount++;
                _logger.LogWarning("Tentativa {RetryCount}/{MaxRetries} - RabbitMQ não disponível: {Error}", 
                    retryCount, maxRetries, ex.Message);
                
                if (retryCount < maxRetries)
                {
                    await Task.Delay(2000, cancellationToken);
                }
            }
        }
        
        throw new InvalidOperationException("Não foi possível conectar ao RabbitMQ após várias tentativas");
    }

    private async Task ConnectToRabbitMQ()
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:HostName"],
            Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = _configuration["RabbitMQ:UserName"],
            Password = _configuration["RabbitMQ:Password"]
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Declarar exchange
        _channel.ExchangeDeclare(exchange: _exchangeName, type: ExchangeType.Topic, durable: true);
        
        // Declarar filas
        _channel.QueueDeclare(queue: "proposta.aprovada", durable: true, exclusive: false, autoDelete: false, arguments: null);
        _channel.QueueDeclare(queue: "proposta.rejeitada", durable: true, exclusive: false, autoDelete: false, arguments: null);
        _channel.QueueDeclare(queue: QueueNames.ContratarPropostaCommandQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
        _channel.QueueDeclare(queue: QueueNames.ContratacaoResponseQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
        
        // Fazer bind das filas ao exchange
        _channel.QueueBind(queue: "proposta.aprovada", exchange: _exchangeName, routingKey: "proposta.aprovada");
        _channel.QueueBind(queue: "proposta.rejeitada", exchange: _exchangeName, routingKey: "proposta.rejeitada");
        _channel.QueueBind(queue: QueueNames.ContratarPropostaCommandQueue, exchange: _exchangeName, routingKey: "contratar.proposta");
        _channel.QueueBind(queue: QueueNames.ContratacaoResponseQueue, exchange: _exchangeName, routingKey: "contratacao.response");
        
        _logger.LogInformation("Conectado ao RabbitMQ com sucesso");
    }

    private async Task HandlePropostaAprovada(JsonElement message)
    {
        var propostaId = message.GetProperty("PropostaId").GetGuid();
        var numeroProposta = message.GetProperty("NumeroProposta").GetString();
        var nomeCliente = message.GetProperty("NomeCliente").GetString();
        var cpfCliente = message.GetProperty("CpfCliente").GetString();
        var tipoSeguro = message.GetProperty("TipoSeguro").GetString();
        var valorPremio = message.GetProperty("ValorPremio").GetDecimal();
        var dataAprovacao = message.GetProperty("DataAprovacao").GetDateTime();
        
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

    private async Task HandleContratarProposta(JsonElement message, IBasicProperties properties)
    {
        try
        {
            var command = JsonSerializer.Deserialize<ContratarPropostaCommand>(message.GetRawText());
            if (command == null) return;

            _logger.LogInformation("Comando de contratação recebido para proposta {PropostaId}", command.PropostaId);

            using var scope = _serviceProvider.CreateScope();
            var contratacaoService = scope.ServiceProvider.GetRequiredService<IContratacaoService>();

            // Criar request de contratação
            var request = new ContratarPropostaRequest
            {
                PropostaId = command.PropostaId,
                ClienteNome = command.ClienteNome,
                ClienteCpf = command.ClienteCpf,
                TipoSeguro = command.TipoSeguro,
                ValorPremio = command.ValorPremio
            };

            // Processar contratação
            var contratacao = await contratacaoService.ContratarPropostaAsync(request);

            // Criar resposta de sucesso
            var response = new ContratacaoService.Infra.Messaging.Contracts.ContratacaoResponse(
                contratacao.Id,
                command.PropostaId,
                contratacao.NumeroContrato,
                contratacao.DataContratacao,
                true,
                null,
                command.CorrelationId
            );

            // Enviar resposta
            var responseJson = JsonSerializer.Serialize(response);
            var responseBody = Encoding.UTF8.GetBytes(responseJson);
            var replyProps = _channel.CreateBasicProperties();
            replyProps.CorrelationId = properties.CorrelationId;

            _channel.BasicPublish(
                exchange: "",
                routingKey: properties.ReplyTo,
                basicProperties: replyProps,
                body: responseBody);

            _logger.LogInformation("Resposta de contratação enviada para proposta {PropostaId}", command.PropostaId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar comando de contratação");
            
            // Enviar resposta de erro
            var errorResponse = new ContratacaoService.Infra.Messaging.Contracts.ContratacaoResponse(
                Guid.Empty,
                Guid.Empty,
                "",
                DateTime.UtcNow,
                false,
                ex.Message,
                Guid.Empty
            );

            var errorJson = JsonSerializer.Serialize(errorResponse);
            var errorBody = Encoding.UTF8.GetBytes(errorJson);
            var replyProps = _channel.CreateBasicProperties();
            replyProps.CorrelationId = properties.CorrelationId;

            _channel.BasicPublish(
                exchange: "",
                routingKey: properties.ReplyTo,
                basicProperties: replyProps,
                body: errorBody);
        }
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