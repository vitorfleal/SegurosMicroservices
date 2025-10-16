namespace ContratacaoService.Domain.Ports.Services;

public interface IPropostaServiceClient
{
    Task<PropostaDto?> ObterPropostaPorIdAsync(Guid propostaId);
}

public record PropostaDto(
    Guid Id,
    string NumeroProposta,
    string NomeCliente,
    string CpfCliente,
    string TipoSeguro,
    decimal ValorPremio,
    int Status,
    DateTime DataCriacao,
    DateTime? DataAtualizacao
);
