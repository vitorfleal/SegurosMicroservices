namespace ContratacaoService.Infra.Messaging.Constants;

public static class QueueNames
{
    public const string SegurosExchange = "seguros.exchange";
    public const string PropostaAprovadaQueue = "proposta.aprovada";
    public const string PropostaRejeitadaQueue = "proposta.rejeitada";
    public const string ContratacaoRealizadaQueue = "contratacao.realizada";
    public const string StatusPropostaResponseQueue = "proposta.status.response";
    public const string VerificarStatusPropostaCommandQueue = "proposta.verificar.status";
    public const string ContratarPropostaCommandQueue = "contratar.proposta";
    public const string ContratacaoResponseQueue = "contratacao.response";
}
