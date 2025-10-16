using PropostaService.Application.DTO;

namespace PropostaService.Application.Interfaces;

public interface IPropostaService
{
    Task<PropostaResponse> CriarPropostaAsync(CriarPropostaRequest request);
    Task<IEnumerable<PropostaResponse>> ListarPropostasAsync();
    Task<PropostaResponse?> ObterPropostaPorIdAsync(Guid id);
    Task<PropostaResponse> AprovarPropostaAsync(Guid id);
    Task<PropostaResponse> RejeitarPropostaAsync(Guid id);
}

