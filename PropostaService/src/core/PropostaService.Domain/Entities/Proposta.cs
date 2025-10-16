using PropostaService.Domain.Enums;
using PropostaService.Domain.ValueObjects;

namespace PropostaService.Domain.Entities;

public class Proposta
{
    public Guid Id { get; private set; }
    public NumeroProposta NumeroProposta { get; private set; }
    public Cliente Cliente { get; private set; }
    public TipoSeguro TipoSeguro { get; private set; }
    public ValorPremio ValorPremio { get; private set; }
    public StatusProposta Status { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataAtualizacao { get; private set; }

    private Proposta() 
    { 
        NumeroProposta = null!;
        Cliente = null!;
        TipoSeguro = null!;
        ValorPremio = null!;
    }

    public Proposta(Cliente cliente, TipoSeguro tipoSeguro, ValorPremio valorPremio)
    {
        Id = Guid.NewGuid();
        NumeroProposta = NumeroProposta.Gerar();
        Cliente = cliente;
        TipoSeguro = tipoSeguro;
        ValorPremio = valorPremio;
        Status = StatusProposta.EmAnalise;
        DataCriacao = DateTime.UtcNow;
    }

    public void Aprovar()
    {
        if (Status != StatusProposta.EmAnalise)
            throw new InvalidOperationException("Apenas propostas em análise podem ser aprovadas");

        Status = StatusProposta.Aprovada;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Rejeitar()
    {
        if (Status != StatusProposta.EmAnalise)
            throw new InvalidOperationException("Apenas propostas em análise podem ser rejeitadas");

        Status = StatusProposta.Rejeitada;
        DataAtualizacao = DateTime.UtcNow;
    }

    public bool PodeSerContratada => Status == StatusProposta.Aprovada;
}

