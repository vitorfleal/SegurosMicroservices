using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using PropostaService.Application.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PropostaService.Infra.RabbitMQ.Services;

public class RabbitMQCommandConsumer : BackgroundService
{
    private IConnection? _connection;
    private IModel? _channel;
    private readonly ILogger<RabbitMQCommandConsumer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;

    public RabbitMQCommandConsumer(IConfiguration configuration, ILogger<RabbitMQCommandConsumer> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        
        _logger.LogInformation("RabbitMQ Command Consumer inicializado");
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
            }

            _channel.BasicAck(ea.DeliveryTag, false);
        };

        _channel.BasicConsume(queue: "proposta.status.request", autoAck: false, consumer: consumer);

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

        // Declarar filas
        _channel.QueueDeclare(queue: "proposta.status.request", durable: true, exclusive: false, autoDelete: false, arguments: null);
        _channel.QueueDeclare(queue: "proposta.status.response", durable: true, exclusive: false, autoDelete: false, arguments: null);
        
        _logger.LogInformation("Conectado ao RabbitMQ com sucesso");
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}