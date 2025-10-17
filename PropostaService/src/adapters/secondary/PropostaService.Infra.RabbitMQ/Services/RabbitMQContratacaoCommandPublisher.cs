using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PropostaService.Infra.Messaging.Contracts;
using PropostaService.Infra.Messaging.Constants;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PropostaService.Infra.RabbitMQ.Services;

public class RabbitMQContratacaoCommandPublisher : IDisposable
{
    private IConnection? _connection;
    private IModel? _channel;
    private readonly ILogger<RabbitMQContratacaoCommandPublisher> _logger;
    private readonly IConfiguration _configuration;
    private string? _replyQueueName;
    private EventingBasicConsumer? _consumer;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<ContratacaoResponse>> _callbackMapper = new();
    private readonly object _lock = new object();

    public RabbitMQContratacaoCommandPublisher(IConfiguration configuration, ILogger<RabbitMQContratacaoCommandPublisher> logger)
    {
        _logger = logger;
        _configuration = configuration;
        
        _logger.LogInformation("RabbitMQ Contratação Command Publisher inicializado");
    }

    private void EnsureConnected()
    {
        if (_connection?.IsOpen == true && _channel?.IsOpen == true)
            return;

        lock (_lock)
        {
            if (_connection?.IsOpen == true && _channel?.IsOpen == true)
                return;

            var factory = new ConnectionFactory
            {
                HostName = _configuration["RabbitMQ:HostName"],
                Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = _configuration["RabbitMQ:UserName"],
                Password = _configuration["RabbitMQ:Password"]
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _replyQueueName = _channel.QueueDeclare().QueueName;

            _consumer = new EventingBasicConsumer(_channel);
            _consumer.Received += (model, ea) =>
            {
                if (!_callbackMapper.TryRemove(ea.BasicProperties.CorrelationId, out var tcs))
                    return;
                    
                var body = ea.Body.ToArray();
                var response = JsonSerializer.Deserialize<ContratacaoResponse>(Encoding.UTF8.GetString(body));
                tcs.TrySetResult(response!);
            };

            _channel.BasicConsume(consumer: _consumer, queue: _replyQueueName, autoAck: true);
            
            _logger.LogInformation("Conectado ao RabbitMQ com sucesso");
        }
    }

    public async Task<ContratacaoResponse?> EnviarComandoContratacaoAsync(ContratarPropostaCommand command)
    {
        try
        {
            EnsureConnected();

            var correlationId = Guid.NewGuid().ToString();
            var tcs = new TaskCompletionSource<ContratacaoResponse>();
            _callbackMapper.TryAdd(correlationId, tcs);

            var props = _channel.CreateBasicProperties();
            props.CorrelationId = correlationId;
            props.ReplyTo = _replyQueueName;

            var json = JsonSerializer.Serialize(command);
            var body = Encoding.UTF8.GetBytes(json);

            _channel.BasicPublish(
                exchange: "",
                routingKey: QueueNames.ContratarPropostaCommandQueue,
                basicProperties: props,
                body: body);

            _logger.LogInformation("Comando de contratação enviado para proposta {PropostaId}", command.PropostaId);

            // Wait for the response, with a timeout
            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(10));
            var completedTask = await Task.WhenAny(tcs.Task, timeoutTask);

            if (completedTask == timeoutTask)
            {
                _callbackMapper.TryRemove(correlationId, out _);
                _logger.LogWarning("Timeout ao enviar comando de contratação para proposta {PropostaId}", command.PropostaId);
                return null;
            }

            return await tcs.Task;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar comando de contratação para proposta {PropostaId}", command.PropostaId);
            return null;
        }
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}