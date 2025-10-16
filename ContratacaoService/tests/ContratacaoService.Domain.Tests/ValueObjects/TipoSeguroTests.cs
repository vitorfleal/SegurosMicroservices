using ContratacaoService.Domain.ValueObjects;
using Xunit;

namespace ContratacaoService.Domain.Tests.ValueObjects;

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
    [InlineData("InvalidType")]
    [InlineData("auto")] // lowercase
    public void TipoSeguro_InvalidType_ShouldThrowArgumentException(string tipo)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new TipoSeguro(tipo));
    }

    [Fact]
    public void TipoSeguro_NullType_ShouldThrowArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new TipoSeguro(null!));
    }
}

