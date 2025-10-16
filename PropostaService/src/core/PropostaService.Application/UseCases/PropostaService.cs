using PropostaService.Application.DTO;
using PropostaService.Application.Interfaces;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Ports.Repositories;
using PropostaService.Domain.ValueObjects;
using PropostaService.Domain.Ports.Services;

namespace PropostaService.Application.UseCases;

public class PropostaService : IPropostaService
{
    private readonly IPropostaRepository _repository;
    private readonly IMessagePublisher _messagePublisher;

    public PropostaService(IPropostaRepository repository, IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _messagePublisher = messagePublisher;
    }

    public async Task<PropostaResponse> CriarPropostaAsync(CriarPropostaRequest request)
    {
        var cpf = new Cpf(request.CpfCliente);
        var cliente = new Cliente(request.NomeCliente, cpf);
        var tipoSeguro = new TipoSeguro(request.TipoSeguro);
        var valorPremio = new ValorPremio(request.ValorPremio);

        var proposta = new Proposta(cliente, tipoSeguro, valorPremio);
        await _repository.SalvarAsync(proposta);

        return MapearParaResponse(proposta);
    }

    public async Task<IEnumerable<PropostaResponse>> ListarPropostasAsync()
    {
        var propostas = await _repository.ListarAsync();
        return propostas.Select(MapearParaResponse);
    }

    public async Task<PropostaResponse?> ObterPropostaPorIdAsync(Guid id)
    {
        var proposta = await _repository.ObterPorIdAsync(id);
        return proposta == null ? null : MapearParaResponse(proposta);
    }

    public async Task<PropostaResponse> AprovarPropostaAsync(Guid id)
    {
        var proposta = await _repository.ObterPorIdAsync(id);
        if (proposta == null)
            throw new ArgumentException("Proposta não encontrada");

        proposta.Aprovar();
        await _repository.AtualizarAsync(proposta);

        // Publicar evento de proposta aprovada
        await _messagePublisher.PublishPropostaAprovadaAsync(
            proposta.Id,
            proposta.NumeroProposta.Valor,
            proposta.Cliente.Nome,
            proposta.Cliente.Cpf.ToString(),
            proposta.TipoSeguro.Valor,
            proposta.ValorPremio.Valor,
            proposta.DataAtualizacao ?? DateTime.UtcNow
        );

        return MapearParaResponse(proposta);
    }

    public async Task<PropostaResponse> RejeitarPropostaAsync(Guid id)
    {
        var proposta = await _repository.ObterPorIdAsync(id);
        if (proposta == null)
            throw new ArgumentException("Proposta não encontrada");

        proposta.Rejeitar();
        await _repository.AtualizarAsync(proposta);

        // Publicar evento de proposta rejeitada
        await _messagePublisher.PublishPropostaRejeitadaAsync(
            proposta.Id,
            proposta.NumeroProposta.Valor,
            proposta.Cliente.Nome,
            proposta.Cliente.Cpf.ToString(),
            proposta.TipoSeguro.Valor,
            proposta.ValorPremio.Valor,
            proposta.DataAtualizacao ?? DateTime.UtcNow,
            "Proposta rejeitada por critérios de análise"
        );

        return MapearParaResponse(proposta);
    }

    private static PropostaResponse MapearParaResponse(Proposta proposta)
    {
        return new PropostaResponse
        {
            Id = proposta.Id,
            NumeroProposta = proposta.NumeroProposta.Valor,
            NomeCliente = proposta.Cliente.Nome,
            CpfCliente = proposta.Cliente.Cpf.ToString(),
            TipoSeguro = proposta.TipoSeguro.Valor,
            ValorPremio = proposta.ValorPremio.Valor,
            Status = proposta.Status,
            DataCriacao = proposta.DataCriacao,
            DataAtualizacao = proposta.DataAtualizacao
        };
    }
}

