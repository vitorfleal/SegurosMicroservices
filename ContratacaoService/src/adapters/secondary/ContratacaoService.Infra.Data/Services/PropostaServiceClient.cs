using System.Text.Json;
using Microsoft.Extensions.Configuration;
using ContratacaoService.Domain.Ports.Services;

namespace ContratacaoService.Infra.Data.Services;

public class PropostaServiceClient : IPropostaServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public PropostaServiceClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<PropostaDto?> ObterPropostaPorIdAsync(Guid propostaId)
    {
        try
        {
            var propostaServiceUrl = _configuration["PropostaService:BaseUrl"] ?? "http://localhost:8080";
            var url = $"{propostaServiceUrl}/api/propostas/{propostaId}";

            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var proposta = JsonSerializer.Deserialize<PropostaDto>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return proposta;
        }
        catch (HttpRequestException)
        {
            // Log error
            return null;
        }
        catch (JsonException)
        {
            // Log error
            return null;
        }
    }
}
