using PropostaService.Domain.Entities;

namespace PropostaService.Domain.Ports.Repositories;

public interface IPropostaRepository
{
    Task<Proposta?> ObterPorIdAsync(Guid id);
    Task<Proposta?> ObterPorNumeroAsync(string numero);
    Task<IEnumerable<Proposta>> ListarAsync();
    Task<Proposta> SalvarAsync(Proposta proposta);
    Task AtualizarAsync(Proposta proposta);
}

