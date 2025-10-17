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
    private IConnection? _connection;
    private IModel? _channel;
    private readonly ILogger<RabbitMQMessagePublisher> _logger;
    private readonly string _exchangeName = QueueNames.SegurosExchange;
    private readonly IConfiguration _configuration;
    private readonly object _lock = new object();

    public RabbitMQMessagePublisher(IConfiguration configuration, ILogger<RabbitMQMessagePublisher> logger)
    {
        _logger = logger;
        _configuration = configuration;
        
        _logger.LogInformation("RabbitMQ Message Publisher inicializado");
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

            // Declarar exchange
            _channel.ExchangeDeclare(exchange: _exchangeName, type: ExchangeType.Topic, durable: true);
            
            // Declarar filas
            _channel.QueueDeclare(queue: QueueNames.PropostaAprovadaQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
            _channel.QueueDeclare(queue: QueueNames.PropostaRejeitadaQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
            _channel.QueueDeclare(queue: QueueNames.ContratacaoRealizadaQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
            _channel.QueueDeclare(queue: QueueNames.StatusPropostaResponseQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
            _channel.QueueDeclare(queue: QueueNames.ContratarPropostaCommandQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
            _channel.QueueDeclare(queue: QueueNames.ContratacaoResponseQueue, durable: true, exclusive: false, autoDelete: false, arguments: null);
            
            // Fazer bind das filas ao exchange
            _channel.QueueBind(queue: QueueNames.PropostaAprovadaQueue, exchange: _exchangeName, routingKey: "proposta.aprovada");
            _channel.QueueBind(queue: QueueNames.PropostaRejeitadaQueue, exchange: _exchangeName, routingKey: "proposta.rejeitada");
            _channel.QueueBind(queue: QueueNames.ContratacaoRealizadaQueue, exchange: _exchangeName, routingKey: "contratacao.realizada");
            _channel.QueueBind(queue: QueueNames.StatusPropostaResponseQueue, exchange: _exchangeName, routingKey: "status.proposta.response");
            _channel.QueueBind(queue: QueueNames.ContratarPropostaCommandQueue, exchange: _exchangeName, routingKey: "contratar.proposta");
            _channel.QueueBind(queue: QueueNames.ContratacaoResponseQueue, exchange: _exchangeName, routingKey: "contratacao.response");
            
            _logger.LogInformation("Conectado ao RabbitMQ com sucesso");
        }
    }

    public Task PublishPropostaAprovadaAsync(Guid propostaId, string numeroProposta, string nomeCliente, string cpfCliente, string tipoSeguro, decimal valorPremio, DateTime dataAprovacao)
    {
        try
        {
            EnsureConnected();

            var evento = new PropostaAprovadaEvent
            {
                PropostaId = propostaId,
                NumeroProposta = numeroProposta,
                NomeCliente = nomeCliente,
                CpfCliente = cpfCliente,
                TipoSeguro = tipoSeguro,
                ValorPremio = valorPremio,
                DataAprovacao = dataAprovacao
            };

            var json = JsonSerializer.Serialize(evento);
            var body = Encoding.UTF8.GetBytes(json);

            _channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: "proposta.aprovada",
                basicProperties: null,
                body: body);

            _logger.LogInformation("Evento PropostaAprovada publicado para proposta {PropostaId}", propostaId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao publicar evento PropostaAprovada para proposta {PropostaId}", propostaId);
        }

        return Task.CompletedTask;
    }

    public Task PublishPropostaRejeitadaAsync(Guid propostaId, string numeroProposta, string nomeCliente, string cpfCliente, string tipoSeguro, decimal valorPremio, DateTime dataRejeicao, string motivoRejeicao)
    {
        try
        {
            EnsureConnected();

            var evento = new PropostaRejeitadaEvent
            {
                PropostaId = propostaId,
                NumeroProposta = numeroProposta,
                NomeCliente = nomeCliente,
                CpfCliente = cpfCliente,
                TipoSeguro = tipoSeguro,
                ValorPremio = valorPremio,
                DataRejeicao = dataRejeicao,
                MotivoRejeicao = motivoRejeicao
            };

            var json = JsonSerializer.Serialize(evento);
            var body = Encoding.UTF8.GetBytes(json);

            _channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: "proposta.rejeitada",
                basicProperties: null,
                body: body);

            _logger.LogInformation("Evento PropostaRejeitada publicado para proposta {PropostaId}", propostaId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao publicar evento PropostaRejeitada para proposta {PropostaId}", propostaId);
        }

        return Task.CompletedTask;
    }

    public Task PublishContratacaoRealizadaAsync(Guid contratacaoId, Guid propostaId, string numeroContrato, DateTime dataContratacao)
    {
        try
        {
            EnsureConnected();

            var evento = new ContratacaoRealizadaEvent
            {
                ContratacaoId = contratacaoId,
                PropostaId = propostaId,
                NumeroContrato = numeroContrato,
                DataContratacao = dataContratacao
            };

            var json = JsonSerializer.Serialize(evento);
            var body = Encoding.UTF8.GetBytes(json);

            _channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: "contratacao.realizada",
                basicProperties: null,
                body: body);

            _logger.LogInformation("Evento ContratacaoRealizada publicado para contratação {ContratacaoId}", contratacaoId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao publicar evento ContratacaoRealizada para contratação {ContratacaoId}", contratacaoId);
        }

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}