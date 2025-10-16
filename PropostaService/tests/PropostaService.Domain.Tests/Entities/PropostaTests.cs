using PropostaService.Domain.Entities;
using PropostaService.Domain.Enums;
using PropostaService.Domain.ValueObjects;
using Xunit;

namespace PropostaService.Domain.Tests.Entities;

public class PropostaTests
{
    private readonly Cliente _cliente;
    private readonly TipoSeguro _tipoSeguro;
    private readonly ValorPremio _valorPremio;

    public PropostaTests()
    {
        _cliente = new Cliente("João Silva", new Cpf("111.444.777-35"));
        _tipoSeguro = new TipoSeguro("Auto");
        _valorPremio = new ValorPremio(1500.00m);
    }

    [Fact]
    public void Proposta_ValidData_ShouldCreateSuccessfully()
    {
        // Act
        var proposta = new Proposta(_cliente, _tipoSeguro, _valorPremio);

        // Assert
        Assert.NotNull(proposta);
        Assert.NotEqual(Guid.Empty, proposta.Id);
        Assert.NotNull(proposta.NumeroProposta);
        Assert.Equal(_cliente, proposta.Cliente);
        Assert.Equal(_tipoSeguro, proposta.TipoSeguro);
        Assert.Equal(_valorPremio, proposta.ValorPremio);
        Assert.Equal(StatusProposta.EmAnalise, proposta.Status);
        Assert.True(proposta.DataCriacao <= DateTime.UtcNow);
        Assert.Null(proposta.DataAtualizacao);
    }

    [Fact]
    public void Aprovar_PropostaEmAnalise_ShouldChangeStatusToAprovada()
    {
        // Arrange
        var proposta = new Proposta(_cliente, _tipoSeguro, _valorPremio);

        // Act
        proposta.Aprovar();

        // Assert
        Assert.Equal(StatusProposta.Aprovada, proposta.Status);
        Assert.NotNull(proposta.DataAtualizacao);
        Assert.True(proposta.DataAtualizacao >= proposta.DataCriacao);
    }

    [Fact]
    public void Rejeitar_PropostaEmAnalise_ShouldChangeStatusToRejeitada()
    {
        // Arrange
        var proposta = new Proposta(_cliente, _tipoSeguro, _valorPremio);

        // Act
        proposta.Rejeitar();

        // Assert
        Assert.Equal(StatusProposta.Rejeitada, proposta.Status);
        Assert.NotNull(proposta.DataAtualizacao);
        Assert.True(proposta.DataAtualizacao >= proposta.DataCriacao);
    }

    [Fact]
    public void Aprovar_PropostaAprovada_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var proposta = new Proposta(_cliente, _tipoSeguro, _valorPremio);
        proposta.Aprovar();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => proposta.Aprovar());
    }

    [Fact]
    public void Rejeitar_PropostaRejeitada_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var proposta = new Proposta(_cliente, _tipoSeguro, _valorPremio);
        proposta.Rejeitar();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => proposta.Rejeitar());
    }

    [Fact]
    public void PodeSerContratada_PropostaAprovada_ShouldReturnTrue()
    {
        // Arrange
        var proposta = new Proposta(_cliente, _tipoSeguro, _valorPremio);
        proposta.Aprovar();

        // Act
        var result = proposta.PodeSerContratada;

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData(StatusProposta.EmAnalise)]
    [InlineData(StatusProposta.Rejeitada)]
    public void PodeSerContratada_PropostaNotAprovada_ShouldReturnFalse(StatusProposta status)
    {
        // Arrange
        var proposta = new Proposta(_cliente, _tipoSeguro, _valorPremio);
        
        if (status == StatusProposta.Aprovada)
            proposta.Aprovar();
        else if (status == StatusProposta.Rejeitada)
            proposta.Rejeitar();

        // Act
        var result = proposta.PodeSerContratada;

        // Assert
        Assert.False(result);
    }
}
