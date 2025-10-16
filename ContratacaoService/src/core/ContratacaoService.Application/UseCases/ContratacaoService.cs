using ContratacaoService.Application.DTO;
using ContratacaoService.Application.Interfaces;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Ports.Repositories;
using ContratacaoService.Domain.Ports.Services;
using ContratacaoService.Domain.ValueObjects;

namespace ContratacaoService.Application.UseCases;

public class ContratacaoService : IContratacaoService
{
    private readonly IContratacaoRepository _repository;
    private readonly IPropostaStatusService _propostaStatusService;

    public ContratacaoService(IContratacaoRepository repository, IPropostaStatusService propostaStatusService)
    {
        _repository = repository;
        _propostaStatusService = propostaStatusService;
    }

    public async Task<ContratacaoResponse> ContratarPropostaAsync(ContratarPropostaRequest request)
    {
        // Verificar se já existe contratação para esta proposta
        var contratacaoExistente = await _repository.ObterPorPropostaIdAsync(request.PropostaId);
        if (contratacaoExistente != null)
            throw new InvalidOperationException("Já existe uma contratação para esta proposta");

        // Buscar dados da proposta via mensageria
        var proposta = await _propostaStatusService.ObterStatusPropostaAsync(request.PropostaId);
        if (proposta == null)
            throw new ArgumentException("Proposta não encontrada");

        if (proposta.Status != 1) // 1 = Aprovada
            throw new InvalidOperationException($"A proposta não está aprovada e não pode ser contratada. Status atual: {proposta.Status}");

        // Criar os Value Objects
        var cpf = new Cpf(proposta.CpfCliente);
        var cliente = new Cliente(proposta.NomeCliente, cpf);
        var tipoSeguro = new TipoSeguro(proposta.TipoSeguro);
        var valorPremio = new ValorPremio(proposta.ValorPremio);

        // Criar a contratação
        var contratacao = new Contratacao(request.PropostaId, cliente, tipoSeguro, valorPremio);
        await _repository.SalvarAsync(contratacao);

        return MapearParaResponse(contratacao);
    }

    public async Task<IEnumerable<ContratacaoResponse>> ListarContratacoesAsync()
    {
        var contratacoes = await _repository.ListarAsync();
        return contratacoes.Select(MapearParaResponse);
    }

    public async Task<ContratacaoResponse?> ObterContratacaoPorIdAsync(Guid id)
    {
        var contratacao = await _repository.ObterPorIdAsync(id);
        return contratacao == null ? null : MapearParaResponse(contratacao);
    }

    public async Task<ContratacaoResponse> CancelarContratacaoAsync(Guid id)
    {
        var contratacao = await _repository.ObterPorIdAsync(id);
        if (contratacao == null)
            throw new ArgumentException("Contratação não encontrada");

        contratacao.Cancelar();
        await _repository.AtualizarAsync(contratacao);

        return MapearParaResponse(contratacao);
    }

    public async Task<ContratacaoResponse> SuspenderContratacaoAsync(Guid id)
    {
        var contratacao = await _repository.ObterPorIdAsync(id);
        if (contratacao == null)
            throw new ArgumentException("Contratação não encontrada");

        contratacao.Suspender();
        await _repository.AtualizarAsync(contratacao);

        return MapearParaResponse(contratacao);
    }

    public async Task<ContratacaoResponse> ReativarContratacaoAsync(Guid id)
    {
        var contratacao = await _repository.ObterPorIdAsync(id);
        if (contratacao == null)
            throw new ArgumentException("Contratação não encontrada");

        contratacao.Reativar();
        await _repository.AtualizarAsync(contratacao);

        return MapearParaResponse(contratacao);
    }

    private static ContratacaoResponse MapearParaResponse(Contratacao contratacao)
    {
        return new ContratacaoResponse
        {
            Id = contratacao.Id,
            PropostaId = contratacao.PropostaId,
            NumeroContrato = contratacao.NumeroContrato.Valor,
            DataContratacao = contratacao.DataContratacao,
            Status = contratacao.Status,
            NomeCliente = contratacao.Cliente.Nome,
            CpfCliente = contratacao.Cliente.Cpf.ToString(),
            TipoSeguro = contratacao.TipoSeguro.Valor,
            ValorPremio = contratacao.ValorPremio.Valor
        };
    }
}
