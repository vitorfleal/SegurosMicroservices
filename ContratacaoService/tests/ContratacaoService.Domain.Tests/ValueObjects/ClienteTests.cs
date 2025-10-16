using ContratacaoService.Domain.ValueObjects;
using Xunit;

namespace ContratacaoService.Domain.Tests.ValueObjects;

public class ClienteTests
{
    [Fact]
    public void Cliente_ValidData_ShouldCreateSuccessfully()
    {
        // Arrange
        var nome = "João Silva";
        var cpf = new Cpf("11144477735");

        // Act
        var result = new Cliente(nome, cpf);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(nome, result.Nome);
        Assert.Equal("11144477735", result.Cpf.Valor);
    }

    [Fact]
    public void Cliente_InvalidNome_ShouldThrowArgumentException()
    {
        // Arrange
        var cpf = new Cpf("11144477735");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Cliente("", cpf));
        Assert.Throws<ArgumentException>(() => new Cliente("   ", cpf));
    }

    [Fact]
    public void Cliente_NullCpf_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Cliente("João Silva", null!));
    }
}

