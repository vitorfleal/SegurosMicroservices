namespace ContratacaoService.Application.DTO;

public class ContratarPropostaRequest
{
    public Guid PropostaId { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public string ClienteCpf { get; set; } = string.Empty;
    public string TipoSeguro { get; set; } = string.Empty;
    public decimal ValorPremio { get; set; }
}
