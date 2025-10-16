using PropostaService.Domain.ValueObjects;
using Xunit;

namespace PropostaService.Domain.Tests.ValueObjects;

public class ValorPremioTests
{
    [Theory]
    [InlineData(100.50)]
    [InlineData(1)]
    [InlineData(999999.99)]
    [InlineData(1000000)]
    public void ValorPremio_ValidValue_ShouldCreateSuccessfully(decimal valor)
    {
        // Act
        var result = new ValorPremio(valor);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(valor, result.Valor);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100.50)]
    public void ValorPremio_ZeroOrNegativeValue_ShouldThrowArgumentException(decimal valor)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new ValorPremio(valor));
    }

    [Fact]
    public void ValorPremio_ValueAboveMaximum_ShouldThrowArgumentException()
    {
        // Arrange
        var valor = 1000000.01m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new ValorPremio(valor));
    }

    [Fact]
    public void ValorPremio_ValueWithMoreThanTwoDecimals_ShouldRoundToTwoDecimals()
    {
        // Arrange
        var valor = 100.123m;

        // Act
        var result = new ValorPremio(valor);

        // Assert
        Assert.Equal(100.12m, result.Valor);
    }
}
