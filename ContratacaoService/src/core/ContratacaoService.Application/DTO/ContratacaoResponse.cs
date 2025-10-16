using ContratacaoService.Domain.Enums;

namespace ContratacaoService.Application.DTO;

public class ContratacaoResponse
{
    public Guid Id { get; set; }
    public Guid PropostaId { get; set; }
    public string NumeroContrato { get; set; } = string.Empty;
    public DateTime DataContratacao { get; set; }
    public StatusContratacao Status { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
    public string CpfCliente { get; set; } = string.Empty;
    public string TipoSeguro { get; set; } = string.Empty;
    public decimal ValorPremio { get; set; }
}
