using System.Text.RegularExpressions;

namespace ContratacaoService.Domain.ValueObjects;

public class Cpf
{
    public string Valor { get; private set; }

    private Cpf() 
    { 
        Valor = string.Empty;
    }

    public Cpf(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("CPF é obrigatório");

        var cpfLimpo = RemoverFormatacao(valor);
        
        if (!ValidarCpf(cpfLimpo))
            throw new ArgumentException("CPF inválido");

        Valor = cpfLimpo;
    }

    private static string RemoverFormatacao(string cpf)
    {
        return Regex.Replace(cpf, @"[^\d]", "");
    }

    private static bool ValidarCpf(string cpf)
    {
        if (cpf.Length != 11 || cpf.All(c => c == cpf[0]))
            return false;

        var soma = 0;
        for (int i = 0; i < 9; i++)
            soma += int.Parse(cpf[i].ToString()) * (10 - i);

        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;

        if (int.Parse(cpf[9].ToString()) != digito1)
            return false;

        soma = 0;
        for (int i = 0; i < 10; i++)
            soma += int.Parse(cpf[i].ToString()) * (11 - i);

        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;

        return int.Parse(cpf[10].ToString()) == digito2;
    }

    public override string ToString()
    {
        return $"{Valor.Substring(0, 3)}.{Valor.Substring(3, 3)}.{Valor.Substring(6, 3)}-{Valor.Substring(9, 2)}";
    }
}
