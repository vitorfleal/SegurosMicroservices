using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Enums;
using ContratacaoService.Domain.ValueObjects;
using Xunit;

namespace ContratacaoService.Domain.Tests.Entities;

public class ContratacaoTests
{
    [Fact]
    public void Contratacao_Create_ShouldCreateSuccessfully()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var cliente = new Cliente("João Silva", new Cpf("11144477735"));
        var tipoSeguro = new TipoSeguro("Auto");
        var valorPremio = new ValorPremio(1000.00m);

        // Act
        var result = new Contratacao(propostaId, cliente, tipoSeguro, valorPremio);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(propostaId, result.PropostaId);
        Assert.Equal(cliente, result.Cliente);
        Assert.Equal(tipoSeguro, result.TipoSeguro);
        Assert.Equal(valorPremio, result.ValorPremio);
        Assert.Equal(StatusContratacao.Ativa, result.Status);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.True(result.DataContratacao > DateTime.MinValue);
        Assert.NotNull(result.NumeroContrato);
        Assert.StartsWith("CONT", result.NumeroContrato.Valor);
    }

    [Fact]
    public void Contratacao_Suspender_ShouldChangeStatusToSuspensa()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var cliente = new Cliente("João Silva", new Cpf("11144477735"));
        var tipoSeguro = new TipoSeguro("Auto");
        var valorPremio = new ValorPremio(1000.00m);
        var contratacao = new Contratacao(propostaId, cliente, tipoSeguro, valorPremio);

        // Act
        contratacao.Suspender();

        // Assert
        Assert.Equal(StatusContratacao.Suspensa, contratacao.Status);
    }

    [Fact]
    public void Contratacao_Cancelar_ShouldChangeStatusToCancelada()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var cliente = new Cliente("João Silva", new Cpf("11144477735"));
        var tipoSeguro = new TipoSeguro("Auto");
        var valorPremio = new ValorPremio(1000.00m);
        var contratacao = new Contratacao(propostaId, cliente, tipoSeguro, valorPremio);

        // Act
        contratacao.Cancelar();

        // Assert
        Assert.Equal(StatusContratacao.Cancelada, contratacao.Status);
    }

    [Fact]
    public void Contratacao_Reativar_ShouldChangeStatusToAtiva()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var cliente = new Cliente("João Silva", new Cpf("11144477735"));
        var tipoSeguro = new TipoSeguro("Auto");
        var valorPremio = new ValorPremio(1000.00m);
        var contratacao = new Contratacao(propostaId, cliente, tipoSeguro, valorPremio);
        contratacao.Suspender();

        // Act
        contratacao.Reativar();

        // Assert
        Assert.Equal(StatusContratacao.Ativa, contratacao.Status);
    }

    [Fact]
    public void Contratacao_ReativarFromCancelada_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var cliente = new Cliente("João Silva", new Cpf("11144477735"));
        var tipoSeguro = new TipoSeguro("Auto");
        var valorPremio = new ValorPremio(1000.00m);
        var contratacao = new Contratacao(propostaId, cliente, tipoSeguro, valorPremio);
        contratacao.Cancelar();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => contratacao.Reativar());
    }
}
