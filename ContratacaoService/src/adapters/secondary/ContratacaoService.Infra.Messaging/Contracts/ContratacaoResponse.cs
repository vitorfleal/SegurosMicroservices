namespace ContratacaoService.Infra.Messaging.Contracts;

public class ContratacaoResponse
{
    public Guid ContratacaoId { get; set; }
    public Guid PropostaId { get; set; }
    public string NumeroContrato { get; set; } = string.Empty;
    public DateTime DataContratacao { get; set; }
    public bool Sucesso { get; set; }
    public string? Erro { get; set; }
    public Guid CorrelationId { get; set; }

    public ContratacaoResponse() { }

    public ContratacaoResponse(Guid contratacaoId, Guid propostaId, string numeroContrato, DateTime dataContratacao, bool sucesso, string? erro, Guid correlationId)
    {
        ContratacaoId = contratacaoId;
        PropostaId = propostaId;
        NumeroContrato = numeroContrato;
        DataContratacao = dataContratacao;
        Sucesso = sucesso;
        Erro = erro;
        CorrelationId = correlationId;
    }
}
