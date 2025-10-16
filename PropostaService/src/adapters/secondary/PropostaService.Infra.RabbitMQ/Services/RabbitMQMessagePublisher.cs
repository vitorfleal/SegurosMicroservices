using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PropostaService.Domain.Ports.Services;
using PropostaService.Infra.Messaging.Contracts;
using PropostaService.Infra.Messaging.Constants;
using RabbitMQ.Client;

namespace PropostaService.Infra.RabbitMQ.Services;

public class RabbitMQMessagePublisher : IMessagePublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQMessagePublisher> _logger;
    private readonly string _exchangeName = QueueNames.SegurosExchange;

    public RabbitMQMessagePublisher(IConfiguration configuration, ILogger<RabbitMQMessagePublisher> logger)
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
        _channel.QueueDeclare(queue: QueueNames.PropostaAprovadaQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
        _channel.QueueDeclare(queue: QueueNames.PropostaRejeitadaQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
        _channel.QueueDeclare(queue: QueueNames.ContratacaoRealizadaQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
        _channel.QueueDeclare(queue: QueueNames.StatusPropostaResponseQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
        
        // Fazer bind das filas ao exchange
        _channel.QueueBind(queue: QueueNames.PropostaAprovadaQueue, exchange: _exchangeName, routingKey: "proposta.aprovada");
        _channel.QueueBind(queue: QueueNames.PropostaRejeitadaQueue, exchange: _exchangeName, routingKey: "proposta.rejeitada");
        _channel.QueueBind(queue: QueueNames.ContratacaoRealizadaQueue, exchange: _exchangeName, routingKey: "contratacao.realizada");
        _channel.QueueBind(queue: QueueNames.StatusPropostaResponseQueue, exchange: _exchangeName, routingKey: "status.proposta.response");
        
        _logger.LogInformation("RabbitMQ Message Publisher inicializado");
    }

    public Task PublishPropostaAprovadaAsync(Guid propostaId, string numeroProposta, string nomeCliente, string cpfCliente, string tipoSeguro, decimal valorPremio, DateTime dataAprovacao)
    {
        var message = new PropostaAprovadaEvent(propostaId, numeroProposta, nomeCliente, cpfCliente, tipoSeguro, valorPremio, dataAprovacao);
        PublishMessage(message, "proposta.aprovada");
        
        _logger.LogInformation("Evento PropostaAprovada publicado para proposta {PropostaId}", propostaId);
        
        return Task.CompletedTask;
    }

    public Task PublishPropostaRejeitadaAsync(Guid propostaId, string numeroProposta, string nomeCliente, string cpfCliente, string tipoSeguro, decimal valorPremio, DateTime dataRejeicao, string motivoRejeicao)
    {
        var message = new PropostaRejeitadaEvent(propostaId, numeroProposta, nomeCliente, cpfCliente, tipoSeguro, valorPremio, dataRejeicao, motivoRejeicao);
        PublishMessage(message, "proposta.rejeitada");
        
        _logger.LogInformation("Evento PropostaRejeitada publicado para proposta {PropostaId}", propostaId);
        
        return Task.CompletedTask;
    }

    public Task PublishContratacaoRealizadaAsync(Guid contratacaoId, Guid propostaId, string numeroContrato, DateTime dataContratacao)
    {
        var message = new ContratacaoRealizadaEvent(contratacaoId, propostaId, numeroContrato, dataContratacao);
        PublishMessage(message, "contratacao.realizada");
        
        _logger.LogInformation("Evento ContratacaoRealizada publicado para contratação {ContratacaoId}", contratacaoId);
        
        return Task.CompletedTask;
    }

    public Task PublishStatusPropostaResponseAsync(Guid correlationId, Guid propostaId, string numeroProposta, string nomeCliente, string cpfCliente, string tipoSeguro, decimal valorPremio, int status)
    {
        var message = new StatusPropostaResponse(propostaId, numeroProposta, nomeCliente, cpfCliente, tipoSeguro, valorPremio, status);
        var properties = _channel.CreateBasicProperties();
        properties.CorrelationId = correlationId.ToString();
        PublishMessage(message, "status.proposta.response", properties);
        
        _logger.LogInformation("Resposta de status publicada para proposta {PropostaId}", propostaId);
        
        return Task.CompletedTask;
    }

    private void PublishMessage<T>(T message, string routingKey, IBasicProperties? properties = null)
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);
        _channel.BasicPublish(exchange: _exchangeName, routingKey: routingKey, basicProperties: properties, body: body);
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}
