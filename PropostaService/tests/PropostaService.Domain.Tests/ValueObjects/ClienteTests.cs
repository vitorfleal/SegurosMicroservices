using PropostaService.Domain.ValueObjects;
using Xunit;

namespace PropostaService.Domain.Tests.ValueObjects;

public class ClienteTests
{
    [Fact]
    public void Cliente_ValidData_ShouldCreateSuccessfully()
    {
        // Arrange
        var nome = "João Silva";
        var cpf = new Cpf("111.444.777-35");

        // Act
        var result = new Cliente(nome, cpf);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(nome, result.Nome);
        Assert.Equal(cpf, result.Cpf);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null!)]
    public void Cliente_EmptyOrNullNome_ShouldThrowArgumentException(string? nome)
    {
        // Arrange
        var cpf = new Cpf("111.444.777-35");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Cliente(nome!, cpf));
    }

    [Fact]
    public void Cliente_NullCpf_ShouldThrowArgumentNullException()
    {
        // Arrange
        var nome = "João Silva";

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Cliente(nome, null!));
    }

    [Fact]
    public void Cliente_NomeWithSpaces_ShouldTrimSpaces()
    {
        // Arrange
        var nome = "  João Silva  ";
        var cpf = new Cpf("111.444.777-35");

        // Act
        var result = new Cliente(nome, cpf);

        // Assert
        Assert.Equal("João Silva", result.Nome);
    }
}
