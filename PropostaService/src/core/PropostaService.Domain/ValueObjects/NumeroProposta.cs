namespace PropostaService.Domain.ValueObjects;

public class NumeroProposta
{
    public string Valor { get; private set; }

    private NumeroProposta() 
    { 
        Valor = string.Empty;
    }

    private NumeroProposta(string valor)
    {
        Valor = valor;
    }

    public static NumeroProposta Gerar()
    {
        var numero = $"PROP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        return new NumeroProposta(numero);
    }

    public static NumeroProposta Criar(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("Número da proposta é obrigatório");

        return new NumeroProposta(valor);
    }
}

