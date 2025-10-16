using ContratacaoService.Application.DTO;
using ContratacaoService.Application.Interfaces;
using ContratacaoService.Application.UseCases;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Enums;
using ContratacaoService.Domain.Ports.Repositories;
using ContratacaoService.Domain.Ports.Services;
using ContratacaoService.Domain.ValueObjects;
using Moq;
using Xunit;

namespace ContratacaoService.Application.Tests.UseCases;

public class ContratacaoServiceTests
{
    private readonly Mock<IContratacaoRepository> _repositoryMock;
    private readonly Mock<IPropostaStatusService> _propostaStatusServiceMock;
    private readonly IContratacaoService _service;

    public ContratacaoServiceTests()
    {
        _repositoryMock = new Mock<IContratacaoRepository>();
        _propostaStatusServiceMock = new Mock<IPropostaStatusService>();
        _service = new Application.UseCases.ContratacaoService(_repositoryMock.Object, _propostaStatusServiceMock.Object);
    }

    [Fact]
    public async Task ContratarProposta_ValidProposta_ShouldCreateContratacao()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var request = new ContratarPropostaRequest
        {
            PropostaId = propostaId
        };

        var propostaResponse = new PropostaStatusResponse(
            propostaId,
            "PROP-001",
            "João Silva",
            "11144477735",
            "Auto",
            1000.00m,
            1, // 1 = Aprovada
            DateTime.UtcNow,
            null
        );

        _propostaStatusServiceMock
            .Setup(x => x.ObterStatusPropostaAsync(propostaId))
            .ReturnsAsync(propostaResponse);

        _repositoryMock
            .Setup(x => x.ObterPorPropostaIdAsync(propostaId))
            .ReturnsAsync((Contratacao?)null);

        var cliente = new Cliente("João Silva", new Cpf("11144477735"));
        var tipoSeguro = new TipoSeguro("Auto");
        var valorPremio = new ValorPremio(1000.00m);
        var contratacao = new Contratacao(propostaId, cliente, tipoSeguro, valorPremio);

        _repositoryMock
            .Setup(x => x.SalvarAsync(It.IsAny<Contratacao>()))
            .ReturnsAsync(contratacao);

        // Act
        var result = await _service.ContratarPropostaAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(propostaId, result.PropostaId);
        Assert.Equal("João Silva", result.NomeCliente);
        Assert.Equal("Auto", result.TipoSeguro);
        Assert.Equal(1000.00m, result.ValorPremio);
        Assert.Equal(StatusContratacao.Ativa, result.Status);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.True(result.DataContratacao > DateTime.MinValue);
        Assert.StartsWith("CONT", result.NumeroContrato);

        _propostaStatusServiceMock.Verify(x => x.ObterStatusPropostaAsync(propostaId), Times.Once);
        _repositoryMock.Verify(x => x.SalvarAsync(It.IsAny<Contratacao>()), Times.Once);
    }

    [Fact]
    public async Task ContratarProposta_PropostaNotFound_ShouldThrowArgumentException()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var request = new ContratarPropostaRequest
        {
            PropostaId = propostaId
        };

        _propostaStatusServiceMock
            .Setup(x => x.ObterStatusPropostaAsync(propostaId))
            .ReturnsAsync((PropostaStatusResponse?)null);

        _repositoryMock
            .Setup(x => x.ObterPorPropostaIdAsync(propostaId))
            .ReturnsAsync((Contratacao?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.ContratarPropostaAsync(request));

        _propostaStatusServiceMock.Verify(x => x.ObterStatusPropostaAsync(propostaId), Times.Once);
        _repositoryMock.Verify(x => x.SalvarAsync(It.IsAny<Contratacao>()), Times.Never);
    }

    [Fact]
    public async Task ContratarProposta_PropostaNotApproved_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var request = new ContratarPropostaRequest
        {
            PropostaId = propostaId
        };

        var propostaResponse = new PropostaStatusResponse(
            propostaId,
            "PROP-001",
            "João Silva",
            "11144477735",
            "Auto",
            1000.00m,
            0, // 0 = Em Análise
            DateTime.UtcNow,
            null
        );

        _propostaStatusServiceMock
            .Setup(x => x.ObterStatusPropostaAsync(propostaId))
            .ReturnsAsync(propostaResponse);

        _repositoryMock
            .Setup(x => x.ObterPorPropostaIdAsync(propostaId))
            .ReturnsAsync((Contratacao?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.ContratarPropostaAsync(request));

        _propostaStatusServiceMock.Verify(x => x.ObterStatusPropostaAsync(propostaId), Times.Once);
        _repositoryMock.Verify(x => x.SalvarAsync(It.IsAny<Contratacao>()), Times.Never);
    }

    [Fact]
    public async Task ObterContratacaoPorId_ExistingContratacao_ShouldReturnContratacao()
    {
        // Arrange
        var contratacaoId = Guid.NewGuid();
        var propostaId = Guid.NewGuid();
        var cliente = new Cliente("João Silva", new Cpf("11144477735"));
        var tipoSeguro = new TipoSeguro("Auto");
        var valorPremio = new ValorPremio(1000.00m);
        var contratacao = new Contratacao(propostaId, cliente, tipoSeguro, valorPremio);

        _repositoryMock
            .Setup(x => x.ObterPorIdAsync(contratacaoId))
            .ReturnsAsync(contratacao);

        // Act
        var result = await _service.ObterContratacaoPorIdAsync(contratacaoId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(propostaId, result.PropostaId);
        Assert.Equal("João Silva", result.NomeCliente);
        Assert.Equal("Auto", result.TipoSeguro);
        Assert.Equal(1000.00m, result.ValorPremio);
        Assert.Equal(StatusContratacao.Ativa, result.Status);

        _repositoryMock.Verify(x => x.ObterPorIdAsync(contratacaoId), Times.Once);
    }

    [Fact]
    public async Task ObterContratacaoPorId_NonExistingContratacao_ShouldReturnNull()
    {
        // Arrange
        var contratacaoId = Guid.NewGuid();

        _repositoryMock
            .Setup(x => x.ObterPorIdAsync(contratacaoId))
            .ReturnsAsync((Contratacao?)null);

        // Act
        var result = await _service.ObterContratacaoPorIdAsync(contratacaoId);

        // Assert
        Assert.Null(result);

        _repositoryMock.Verify(x => x.ObterPorIdAsync(contratacaoId), Times.Once);
    }

    [Fact]
    public async Task ListarContratacoes_ShouldReturnAllContratacoes()
    {
        // Arrange
        var propostaId1 = Guid.NewGuid();
        var propostaId2 = Guid.NewGuid();
        var cliente1 = new Cliente("João Silva", new Cpf("11144477735"));
        var cliente2 = new Cliente("Maria Santos", new Cpf("12345678909"));
        var tipoSeguro1 = new TipoSeguro("Auto");
        var tipoSeguro2 = new TipoSeguro("Vida");
        var valorPremio1 = new ValorPremio(1000.00m);
        var valorPremio2 = new ValorPremio(2000.00m);

        var contratacoes = new List<Contratacao>
        {
            new Contratacao(propostaId1, cliente1, tipoSeguro1, valorPremio1),
            new Contratacao(propostaId2, cliente2, tipoSeguro2, valorPremio2)
        };

        _repositoryMock
            .Setup(x => x.ListarAsync())
            .ReturnsAsync(contratacoes);

        // Act
        var result = await _service.ListarContratacoesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        Assert.Contains(result, c => c.NomeCliente == "João Silva");
        Assert.Contains(result, c => c.NomeCliente == "Maria Santos");

        _repositoryMock.Verify(x => x.ListarAsync(), Times.Once);
    }
}
