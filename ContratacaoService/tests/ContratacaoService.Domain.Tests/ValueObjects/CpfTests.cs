using ContratacaoService.Domain.ValueObjects;
using Xunit;

namespace ContratacaoService.Domain.Tests.ValueObjects;

public class CpfTests
{
    [Theory]
    [InlineData("11144477735")]
    [InlineData("12345678909")]
    [InlineData("98765432100")]
    public void Cpf_ValidCpf_ShouldCreateSuccessfully(string cpf)
    {
        // Act
        var result = new Cpf(cpf);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(cpf, result.Valor);
    }

    [Theory]
    [InlineData("111.444.777-35")]
    [InlineData("123.456.789-09")]
    public void Cpf_ValidCpfWithFormatting_ShouldRemoveFormatting(string cpf)
    {
        // Act
        var result = new Cpf(cpf);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(cpf.Replace(".", "").Replace("-", ""), result.Valor);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("123456789012")]
    [InlineData("abcdefghijk")]
    [InlineData("00000000000")]
    [InlineData("11111111111")]
    public void Cpf_InvalidCpf_ShouldThrowArgumentException(string cpf)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Cpf(cpf));
    }

    [Fact]
    public void Cpf_NullCpf_ShouldThrowArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Cpf(null!));
    }
}

