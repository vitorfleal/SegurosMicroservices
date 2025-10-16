using ContratacaoService.Application.DTO;

namespace ContratacaoService.Application.Interfaces;

public interface IContratacaoService
{
    Task<ContratacaoResponse> ContratarPropostaAsync(ContratarPropostaRequest request);
    Task<IEnumerable<ContratacaoResponse>> ListarContratacoesAsync();
    Task<ContratacaoResponse?> ObterContratacaoPorIdAsync(Guid id);
    Task<ContratacaoResponse> CancelarContratacaoAsync(Guid id);
    Task<ContratacaoResponse> SuspenderContratacaoAsync(Guid id);
    Task<ContratacaoResponse> ReativarContratacaoAsync(Guid id);
}
