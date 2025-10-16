using ContratacaoService.Domain.ValueObjects;
using ContratacaoService.Domain.Enums;

namespace ContratacaoService.Domain.Entities;

public class Contratacao
{
    public Guid Id { get; private set; }
    public Guid PropostaId { get; private set; }
    public NumeroContrato NumeroContrato { get; private set; }
    public DateTime DataContratacao { get; private set; }
    public StatusContratacao Status { get; private set; }
    public Cliente Cliente { get; private set; }
    public TipoSeguro TipoSeguro { get; private set; }
    public ValorPremio ValorPremio { get; private set; }

    private Contratacao() 
    { 
        NumeroContrato = null!;
        Cliente = null!;
        TipoSeguro = null!;
        ValorPremio = null!;
    }

    public Contratacao(
        Guid propostaId, 
        Cliente cliente, 
        TipoSeguro tipoSeguro, 
        ValorPremio valorPremio)
    {
        Id = Guid.NewGuid();
        PropostaId = propostaId;
        NumeroContrato = NumeroContrato.Gerar();
        DataContratacao = DateTime.UtcNow;
        Status = StatusContratacao.Ativa;
        Cliente = cliente;
        TipoSeguro = tipoSeguro;
        ValorPremio = valorPremio;
    }

    public void Cancelar()
    {
        if (Status != StatusContratacao.Ativa)
            throw new InvalidOperationException("Apenas contratos ativos podem ser cancelados");

        Status = StatusContratacao.Cancelada;
    }

    public void Suspender()
    {
        if (Status != StatusContratacao.Ativa)
            throw new InvalidOperationException("Apenas contratos ativos podem ser suspensos");

        Status = StatusContratacao.Suspensa;
    }

    public void Reativar()
    {
        if (Status != StatusContratacao.Suspensa)
            throw new InvalidOperationException("Apenas contratos suspensos podem ser reativados");

        Status = StatusContratacao.Ativa;
    }
}
