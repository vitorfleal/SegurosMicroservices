namespace ContratacaoService.Domain.ValueObjects;

public class NumeroContrato
{
    public string Valor { get; private set; }

    private NumeroContrato() 
    { 
        Valor = string.Empty;
    }

    private NumeroContrato(string valor)
    {
        Valor = valor;
    }

    public static NumeroContrato Gerar()
    {
        var numero = $"CONT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        return new NumeroContrato(numero);
    }

    public static NumeroContrato Criar(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("Número do contrato é obrigatório");

        return new NumeroContrato(valor);
    }
}
