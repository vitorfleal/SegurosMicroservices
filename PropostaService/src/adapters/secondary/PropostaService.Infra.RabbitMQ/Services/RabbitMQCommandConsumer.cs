using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PropostaService.Application.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Microsoft.Extensions.DependencyInjection;

namespace PropostaService.Infra.RabbitMQ.Services;

public class RabbitMQCommandConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQCommandConsumer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public RabbitMQCommandConsumer(IConfiguration configuration, ILogger<RabbitMQCommandConsumer> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        
        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"],
            Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = configuration["RabbitMQ:UserName"],
            Password = configuration["RabbitMQ:Password"]
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.QueueDeclare(queue: "proposta.status.request", durable: true, exclusive: false, autoDelete: false, arguments: null);
        _channel.QueueDeclare(queue: "proposta.status.response", durable: true, exclusive: false, autoDelete: false, arguments: null);
        
        _logger.LogInformation("RabbitMQ Command Consumer inicializado");
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.ThrowIfCancellationRequested();

        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            var props = ea.BasicProperties;
            var replyProps = _channel.CreateBasicProperties();
            replyProps.CorrelationId = props.CorrelationId;

            _logger.LogInformation("Comando recebido: {Message}", message);

            try
            {
                var command = JsonSerializer.Deserialize<JsonElement>(message);
                var propostaId = command.GetProperty("PropostaId").GetGuid();
                var correlationId = command.GetProperty("CorrelationId").GetString();

                using (var scope = _scopeFactory.CreateScope())
                {
                    var propostaService = scope.ServiceProvider.GetRequiredService<IPropostaService>();
                    var proposta = await propostaService.ObterPropostaPorIdAsync(propostaId);

                    var response = new
                    {
                        PropostaId = proposta?.Id ?? Guid.Empty,
                        NumeroProposta = proposta?.NumeroProposta ?? "",
                        NomeCliente = proposta?.NomeCliente ?? "",
                        CpfCliente = proposta?.CpfCliente ?? "",
                        TipoSeguro = proposta?.TipoSeguro ?? "",
                        ValorPremio = proposta?.ValorPremio ?? 0,
                        Status = proposta != null ? (int)proposta.Status : -1,
                        DataCriacao = proposta?.DataCriacao ?? DateTime.MinValue,
                        DataAtualizacao = proposta?.DataAtualizacao,
                        CorrelationId = correlationId
                    };

                    var responseJson = JsonSerializer.Serialize(response);
                    var responseBody = Encoding.UTF8.GetBytes(responseJson);
                    _channel.BasicPublish(exchange: "", routingKey: props.ReplyTo, basicProperties: replyProps, body: responseBody);
                    
                    _logger.LogInformation("Resposta enviada para proposta {PropostaId}", propostaId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar comando: {Message}", message);
                
                // Enviar resposta de erro
                var errorResponse = new { Error = "Erro interno do servidor", CorrelationId = props.CorrelationId };
                var errorJson = JsonSerializer.Serialize(errorResponse);
                var errorBody = Encoding.UTF8.GetBytes(errorJson);
                _channel.BasicPublish(exchange: "", routingKey: props.ReplyTo, basicProperties: replyProps, body: errorBody);
            }
            finally
            {
                _channel.BasicAck(ea.DeliveryTag, false);
            }
        };

        _channel.BasicConsume(queue: "proposta.status.request", autoAck: false, consumer: consumer);

        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
