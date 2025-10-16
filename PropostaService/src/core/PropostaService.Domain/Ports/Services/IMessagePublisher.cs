namespace PropostaService.Domain.Ports.Services;

public interface IMessagePublisher
{
    Task PublishPropostaAprovadaAsync(Guid propostaId, string numeroProposta, string nomeCliente, string cpfCliente, string tipoSeguro, decimal valorPremio, DateTime dataAprovacao);
    Task PublishPropostaRejeitadaAsync(Guid propostaId, string numeroProposta, string nomeCliente, string cpfCliente, string tipoSeguro, decimal valorPremio, DateTime dataRejeicao, string motivoRejeicao);
}
