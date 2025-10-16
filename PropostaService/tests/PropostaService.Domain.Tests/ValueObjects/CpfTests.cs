using PropostaService.Domain.ValueObjects;
using Xunit;

namespace PropostaService.Domain.Tests.ValueObjects;

public class CpfTests
{
    [Theory]
    [InlineData("111.444.777-35")]
    [InlineData("11144477735")]
    [InlineData("123.456.789-09")]
    [InlineData("12345678909")]
    public void Cpf_ValidCpf_ShouldCreateSuccessfully(string cpf)
    {
        // Act
        var result = new Cpf(cpf);

        // Assert
        Assert.NotNull(result);
        if (cpf.Contains("111.444.777-35") || cpf.Contains("11144477735"))
        {
            Assert.Equal("11144477735", result.Valor);
        }
        else
        {
            Assert.Equal("12345678909", result.Valor);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null!)]
    public void Cpf_EmptyOrNullCpf_ShouldThrowArgumentException(string? cpf)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Cpf(cpf!));
    }

    [Theory]
    [InlineData("123.456.789-01")] // CPF inválido
    [InlineData("111.111.111-11")] // Todos os dígitos iguais
    [InlineData("12345678901")]    // CPF inválido
    [InlineData("123")]            // Muito curto
    [InlineData("123456789012")]   // Muito longo
    public void Cpf_InvalidCpf_ShouldThrowArgumentException(string cpf)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Cpf(cpf));
    }

    [Fact]
    public void ToString_ValidCpf_ShouldReturnFormattedCpf()
    {
        // Arrange
        var cpf = new Cpf("11144477735");

        // Act
        var result = cpf.ToString();

        // Assert
        Assert.Equal("111.444.777-35", result);
    }
}
