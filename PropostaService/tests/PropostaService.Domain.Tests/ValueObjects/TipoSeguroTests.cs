using PropostaService.Domain.ValueObjects;
using Xunit;

namespace PropostaService.Domain.Tests.ValueObjects;

public class TipoSeguroTests
{
    [Theory]
    [InlineData("Auto")]
    [InlineData("Vida")]
    [InlineData("Residencial")]
    [InlineData("Saúde")]
    public void TipoSeguro_ValidType_ShouldCreateSuccessfully(string tipo)
    {
        // Act
        var result = new TipoSeguro(tipo);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(tipo, result.Valor);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null!)]
    public void TipoSeguro_EmptyOrNullType_ShouldThrowArgumentException(string? tipo)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new TipoSeguro(tipo!));
    }

    [Theory]
    [InlineData("Automóvel")]
    [InlineData("Vida Individual")]
    [InlineData("Casa")]
    [InlineData("Saude")]
    [InlineData("INVALID")]
    public void TipoSeguro_InvalidType_ShouldThrowArgumentException(string tipo)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new TipoSeguro(tipo));
    }
}
