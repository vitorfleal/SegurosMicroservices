namespace ContratacaoService.Infra.Messaging.Contracts;

public class VerificarStatusPropostaCommand
{
    public Guid PropostaId { get; set; }
    public Guid CorrelationId { get; set; }

    public VerificarStatusPropostaCommand() { }

    public VerificarStatusPropostaCommand(Guid propostaId, Guid correlationId)
    {
        PropostaId = propostaId;
        CorrelationId = correlationId;
    }
}
