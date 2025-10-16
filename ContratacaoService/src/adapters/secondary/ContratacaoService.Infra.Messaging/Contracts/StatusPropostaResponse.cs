namespace ContratacaoService.Infra.Messaging.Contracts;

public class StatusPropostaResponse
{
    public Guid PropostaId { get; set; }
    public string NumeroProposta { get; set; } = string.Empty;
    public string NomeCliente { get; set; } = string.Empty;
    public string CpfCliente { get; set; } = string.Empty;
    public string TipoSeguro { get; set; } = string.Empty;
    public decimal ValorPremio { get; set; }
    public int Status { get; set; }

    public StatusPropostaResponse() { }

    public StatusPropostaResponse(Guid propostaId, string numeroProposta, string nomeCliente, string cpfCliente, string tipoSeguro, decimal valorPremio, int status)
    {
        PropostaId = propostaId;
        NumeroProposta = numeroProposta;
        NomeCliente = nomeCliente;
        CpfCliente = cpfCliente;
        TipoSeguro = tipoSeguro;
        ValorPremio = valorPremio;
        Status = status;
    }
}
