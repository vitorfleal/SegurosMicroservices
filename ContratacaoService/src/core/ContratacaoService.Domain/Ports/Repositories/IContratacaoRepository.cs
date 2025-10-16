using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Domain.Ports.Repositories;

public interface IContratacaoRepository
{
    Task<Contratacao?> ObterPorIdAsync(Guid id);
    Task<Contratacao?> ObterPorPropostaIdAsync(Guid propostaId);
    Task<IEnumerable<Contratacao>> ListarAsync();
    Task<Contratacao> SalvarAsync(Contratacao contratacao);
    Task AtualizarAsync(Contratacao contratacao);
}
