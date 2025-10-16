using PropostaService.Domain.Enums;

namespace PropostaService.Application.DTO;

public class PropostaResponse
{
    public Guid Id { get; set; }
    public string NumeroProposta { get; set; } = string.Empty;
    public string NomeCliente { get; set; } = string.Empty;
    public string CpfCliente { get; set; } = string.Empty;
    public string TipoSeguro { get; set; } = string.Empty;
    public decimal ValorPremio { get; set; }
    public StatusProposta Status { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }
}

