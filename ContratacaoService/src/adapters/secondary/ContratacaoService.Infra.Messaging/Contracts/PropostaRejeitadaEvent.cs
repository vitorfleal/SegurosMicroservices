namespace ContratacaoService.Infra.Messaging.Contracts;

public class PropostaRejeitadaEvent
{
    public Guid PropostaId { get; set; }
    public string NumeroProposta { get; set; } = string.Empty;
    public string NomeCliente { get; set; } = string.Empty;
    public string CpfCliente { get; set; } = string.Empty;
    public string TipoSeguro { get; set; } = string.Empty;
    public decimal ValorPremio { get; set; }
    public DateTime DataRejeicao { get; set; }
    public string MotivoRejeicao { get; set; } = string.Empty;

    public PropostaRejeitadaEvent() { }

    public PropostaRejeitadaEvent(Guid propostaId, string numeroProposta, string nomeCliente, string cpfCliente, string tipoSeguro, decimal valorPremio, DateTime dataRejeicao, string motivoRejeicao)
    {
        PropostaId = propostaId;
        NumeroProposta = numeroProposta;
        NomeCliente = nomeCliente;
        CpfCliente = cpfCliente;
        TipoSeguro = tipoSeguro;
        ValorPremio = valorPremio;
        DataRejeicao = dataRejeicao;
        MotivoRejeicao = motivoRejeicao;
    }
}
