using ContratacaoService.Domain.ValueObjects;
using Xunit;

namespace ContratacaoService.Domain.Tests.ValueObjects;

public class ValorPremioTests
{
    [Theory]
    [InlineData(100.00)]
    [InlineData(1000.50)]
    [InlineData(10000.00)]
    [InlineData(0.01)]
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
    [InlineData(-100)]
    [InlineData(-0.01)]
    public void ValorPremio_InvalidValue_ShouldThrowArgumentException(decimal valor)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new ValorPremio(valor));
    }
}

