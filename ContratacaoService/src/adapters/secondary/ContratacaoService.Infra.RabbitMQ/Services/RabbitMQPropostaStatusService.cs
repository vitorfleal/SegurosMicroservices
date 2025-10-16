using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ContratacaoService.Domain.Ports.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ContratacaoService.Infra.RabbitMQ.Services;

public class RabbitMQPropostaStatusService : IPropostaStatusService, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQPropostaStatusService> _logger;
    private readonly string _replyQueueName;
    private readonly EventingBasicConsumer _consumer;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<PropostaStatusResponse>> _callbackMapper = new();

    public RabbitMQPropostaStatusService(IConfiguration configuration, ILogger<RabbitMQPropostaStatusService> logger)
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
        _replyQueueName = _channel.QueueDeclare().QueueName; // Declare an exclusive, auto-delete, non-durable queue for replies

        _consumer = new EventingBasicConsumer(_channel);
        _consumer.Received += (model, ea) =>
        {
            if (!_callbackMapper.TryRemove(ea.BasicProperties.CorrelationId, out var tcs))
                return;
                
            var body = ea.Body.ToArray();
            var response = JsonSerializer.Deserialize<PropostaStatusResponse>(Encoding.UTF8.GetString(body));
            tcs.TrySetResult(response!);
        };

        _channel.BasicConsume(consumer: _consumer, queue: _replyQueueName, autoAck: true);
        
        _logger.LogInformation("RabbitMQ Proposta Status Service inicializado");
    }

    public async Task<PropostaStatusResponse?> ObterStatusPropostaAsync(Guid propostaId)
    {
        var correlationId = Guid.NewGuid().ToString();
        var tcs = new TaskCompletionSource<PropostaStatusResponse>();
        _callbackMapper.TryAdd(correlationId, tcs);

        var props = _channel.CreateBasicProperties();
        props.CorrelationId = correlationId;
        props.ReplyTo = _replyQueueName;

        var command = new { PropostaId = propostaId, CorrelationId = correlationId };
        var json = JsonSerializer.Serialize(command);
        var body = Encoding.UTF8.GetBytes(json);

        _channel.BasicPublish(
            exchange: "", // Default exchange for direct queue publishing
            routingKey: "proposta.status.request",
            basicProperties: props,
            body: body);

        _logger.LogInformation("Solicitação de status enviada para proposta {PropostaId}", propostaId);

        // Wait for the response, with a timeout
        var timeoutTask = Task.Delay(TimeSpan.FromSeconds(10)); // 10 second timeout
        var completedTask = await Task.WhenAny(tcs.Task, timeoutTask);

        if (completedTask == timeoutTask)
        {
            _callbackMapper.TryRemove(correlationId, out _); // Clean up if timed out
            _logger.LogWarning("Timeout ao obter status da proposta {PropostaId}", propostaId);
            return null; // Or throw a TimeoutException
        }

        return await tcs.Task;
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}
