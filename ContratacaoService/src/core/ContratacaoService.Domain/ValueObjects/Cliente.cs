namespace ContratacaoService.Domain.ValueObjects;

public class Cliente
{
    public string Nome { get; private set; }
    public Cpf Cpf { get; private set; }

    private Cliente() 
    { 
        Nome = string.Empty;
        Cpf = null!;
    }

    public Cliente(string nome, Cpf cpf)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do cliente é obrigatório");

        Nome = nome.Trim();
        Cpf = cpf ?? throw new ArgumentNullException(nameof(cpf));
    }
}
