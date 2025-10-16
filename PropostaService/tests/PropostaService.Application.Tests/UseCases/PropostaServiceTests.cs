using Moq;
using PropostaService.Application.DTO;
using PropostaService.Application.UseCases;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Enums;
using PropostaService.Domain.Ports.Repositories;
using PropostaService.Domain.Ports.Services;
using PropostaService.Domain.ValueObjects;
using Xunit;

namespace PropostaService.Application.Tests.UseCases;

public class PropostaServiceTests
{
    private readonly Mock<IPropostaRepository> _repositoryMock;
    private readonly Mock<IMessagePublisher> _messagePublisherMock;
    private readonly Application.UseCases.PropostaService _service;

    public PropostaServiceTests()
    {
        _repositoryMock = new Mock<IPropostaRepository>();
        _messagePublisherMock = new Mock<IMessagePublisher>();
        _service = new Application.UseCases.PropostaService(_repositoryMock.Object, _messagePublisherMock.Object);
    }

    [Fact]
    public async Task CriarPropostaAsync_ValidRequest_ShouldCreateAndReturnProposta()
    {
        // Arrange
        var request = new CriarPropostaRequest
        {
            NomeCliente = "João Silva",
            CpfCliente = "111.444.777-35",
            TipoSeguro = "Auto",
            ValorPremio = 1500.00m
        };

        var proposta = CreateTestProposta();
        _repositoryMock.Setup(r => r.SalvarAsync(It.IsAny<Proposta>()))
                      .ReturnsAsync(proposta);

        // Act
        var result = await _service.CriarPropostaAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("João Silva", result.NomeCliente);
        Assert.Equal("111.444.777-35", result.CpfCliente);
        Assert.Equal("Auto", result.TipoSeguro);
        Assert.Equal(1500.00m, result.ValorPremio);
        Assert.Equal(StatusProposta.EmAnalise, result.Status);

        _repositoryMock.Verify(r => r.SalvarAsync(It.IsAny<Proposta>()), Times.Once);
    }

    [Fact]
    public async Task CriarPropostaAsync_InvalidCpf_ShouldThrowArgumentException()
    {
        // Arrange
        var request = new CriarPropostaRequest
        {
            NomeCliente = "João Silva",
            CpfCliente = "123.456.789-01", // CPF inválido
            TipoSeguro = "Auto",
            ValorPremio = 1500.00m
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CriarPropostaAsync(request));
        _repositoryMock.Verify(r => r.SalvarAsync(It.IsAny<Proposta>()), Times.Never);
    }

    [Fact]
    public async Task ListarPropostasAsync_ShouldReturnAllPropostas()
    {
        // Arrange
        var propostas = new List<Proposta> { CreateTestProposta() };
        _repositoryMock.Setup(r => r.ListarAsync())
                      .ReturnsAsync(propostas);

        // Act
        var result = await _service.ListarPropostasAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        _repositoryMock.Verify(r => r.ListarAsync(), Times.Once);
    }

    [Fact]
    public async Task ObterPropostaPorIdAsync_ExistingId_ShouldReturnProposta()
    {
        // Arrange
        var id = Guid.NewGuid();
        var proposta = CreateTestProposta();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(id))
                      .ReturnsAsync(proposta);

        // Act
        var result = await _service.ObterPropostaPorIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(proposta.Id, result.Id);
        _repositoryMock.Verify(r => r.ObterPorIdAsync(id), Times.Once);
    }

    [Fact]
    public async Task ObterPropostaPorIdAsync_NonExistingId_ShouldReturnNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(id))
                      .ReturnsAsync((Proposta?)null);

        // Act
        var result = await _service.ObterPropostaPorIdAsync(id);

        // Assert
        Assert.Null(result);
        _repositoryMock.Verify(r => r.ObterPorIdAsync(id), Times.Once);
    }

    [Fact]
    public async Task AprovarPropostaAsync_ExistingProposta_ShouldApproveAndReturnProposta()
    {
        // Arrange
        var id = Guid.NewGuid();
        var proposta = CreateTestProposta();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(id))
                      .ReturnsAsync(proposta);
        _repositoryMock.Setup(r => r.AtualizarAsync(It.IsAny<Proposta>()))
                      .Returns(Task.CompletedTask);

        // Act
        var result = await _service.AprovarPropostaAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(StatusProposta.Aprovada, result.Status);
        _repositoryMock.Verify(r => r.ObterPorIdAsync(id), Times.Once);
        _repositoryMock.Verify(r => r.AtualizarAsync(proposta), Times.Once);
    }

    [Fact]
    public async Task AprovarPropostaAsync_NonExistingProposta_ShouldThrowArgumentException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(id))
                      .ReturnsAsync((Proposta?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.AprovarPropostaAsync(id));
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Proposta>()), Times.Never);
    }

    [Fact]
    public async Task RejeitarPropostaAsync_ExistingProposta_ShouldRejectAndReturnProposta()
    {
        // Arrange
        var id = Guid.NewGuid();
        var proposta = CreateTestProposta();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(id))
                      .ReturnsAsync(proposta);
        _repositoryMock.Setup(r => r.AtualizarAsync(It.IsAny<Proposta>()))
                      .Returns(Task.CompletedTask);

        // Act
        var result = await _service.RejeitarPropostaAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(StatusProposta.Rejeitada, result.Status);
        _repositoryMock.Verify(r => r.ObterPorIdAsync(id), Times.Once);
        _repositoryMock.Verify(r => r.AtualizarAsync(proposta), Times.Once);
    }

    private static Proposta CreateTestProposta()
    {
        var cliente = new Cliente("João Silva", new Cpf("111.444.777-35"));
        var tipoSeguro = new TipoSeguro("Auto");
        var valorPremio = new ValorPremio(1500.00m);
        
        return new Proposta(cliente, tipoSeguro, valorPremio);
    }
}
