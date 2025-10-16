namespace ContratacaoService.Infra.Messaging.Contracts;

public class ContratacaoRealizadaEvent
{
    public Guid ContratacaoId { get; set; }
    public Guid PropostaId { get; set; }
    public string NumeroContrato { get; set; } = string.Empty;
    public DateTime DataContratacao { get; set; }

    public ContratacaoRealizadaEvent() { }

    public ContratacaoRealizadaEvent(Guid contratacaoId, Guid propostaId, string numeroContrato, DateTime dataContratacao)
    {
        ContratacaoId = contratacaoId;
        PropostaId = propostaId;
        NumeroContrato = numeroContrato;
        DataContratacao = dataContratacao;
    }
}
