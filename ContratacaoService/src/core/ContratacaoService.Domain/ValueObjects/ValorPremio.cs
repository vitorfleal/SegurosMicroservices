namespace ContratacaoService.Domain.ValueObjects;

public class ValorPremio
{
    public decimal Valor { get; private set; }

    private ValorPremio() 
    { 
        Valor = 0;
    }

    public ValorPremio(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Valor do prêmio deve ser maior que zero");

        if (valor > 1000000)
            throw new ArgumentException("Valor do prêmio não pode exceder R$ 1.000.000,00");

        Valor = Math.Round(valor, 2);
    }
}
