namespace ContratacaoService.Domain.ValueObjects;

public class TipoSeguro
{
    public string Valor { get; private set; }

    private static readonly string[] TiposValidos = { "Auto", "Vida", "Residencial", "Saúde" };

    private TipoSeguro() 
    { 
        Valor = string.Empty;
    }

    public TipoSeguro(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("Tipo de seguro é obrigatório");

        if (!TiposValidos.Contains(valor))
            throw new ArgumentException($"Tipo de seguro inválido. Tipos válidos: {string.Join(", ", TiposValidos)}");

        Valor = valor;
    }
}
