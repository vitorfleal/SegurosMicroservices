namespace ContratacaoService.Domain.Ports.Services;

public interface IPropostaStatusService
{
    Task<PropostaStatusResponse?> ObterStatusPropostaAsync(Guid propostaId);
}

public record PropostaStatusResponse(
    Guid PropostaId,
    string NumeroProposta,
    string NomeCliente,
    string CpfCliente,
    string TipoSeguro,
    decimal ValorPremio,
    int Status, // 0: Em Analise, 1: Aprovada, 2: Rejeitada
    DateTime DataCriacao,
    DateTime? DataAtualizacao
);
