namespace ContratacaoService.Infra.Messaging.Contracts;

public class ContratarPropostaCommand
{
    public Guid PropostaId { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public string ClienteCpf { get; set; } = string.Empty;
    public string TipoSeguro { get; set; } = string.Empty;
    public decimal ValorPremio { get; set; }
    public Guid CorrelationId { get; set; }

    public ContratarPropostaCommand() { }

    public ContratarPropostaCommand(Guid propostaId, string clienteNome, string clienteCpf, string tipoSeguro, decimal valorPremio, Guid correlationId)
    {
        PropostaId = propostaId;
        ClienteNome = clienteNome;
        ClienteCpf = clienteCpf;
        TipoSeguro = tipoSeguro;
        ValorPremio = valorPremio;
        CorrelationId = correlationId;
    }
}
