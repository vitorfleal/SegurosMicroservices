namespace ContratacaoService.Infra.Messaging.Contracts;

public class PropostaAprovadaEvent
{
    public Guid PropostaId { get; set; }
    public string NumeroProposta { get; set; } = string.Empty;
    public string NomeCliente { get; set; } = string.Empty;
    public string CpfCliente { get; set; } = string.Empty;
    public string TipoSeguro { get; set; } = string.Empty;
    public decimal ValorPremio { get; set; }
    public DateTime DataAprovacao { get; set; }

    public PropostaAprovadaEvent() { }

    public PropostaAprovadaEvent(Guid propostaId, string numeroProposta, string nomeCliente, string cpfCliente, string tipoSeguro, decimal valorPremio, DateTime dataAprovacao)
    {
        PropostaId = propostaId;
        NumeroProposta = numeroProposta;
        NomeCliente = nomeCliente;
        CpfCliente = cpfCliente;
        TipoSeguro = tipoSeguro;
        ValorPremio = valorPremio;
        DataAprovacao = dataAprovacao;
    }
}