using Microsoft.AspNetCore.Mvc;
using ContratacaoService.Application.DTO;
using ContratacaoService.Application.Interfaces;

namespace ContratacaoService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContratacoesController : ControllerBase
{
    private readonly IContratacaoService _contratacaoService;

    public ContratacoesController(IContratacaoService contratacaoService)
    {
        _contratacaoService = contratacaoService;
    }

    /// <summary>
    /// Contratar uma proposta aprovada
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContratacaoResponse>> ContratarProposta([FromBody] ContratarPropostaRequest request)
    {
        try
        {
            var contratacao = await _contratacaoService.ContratarPropostaAsync(request);
            return CreatedAtAction(nameof(ObterContratacao), new { id = contratacao.Id }, contratacao);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Listar todas as contratações
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ContratacaoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ContratacaoResponse>>> ListarContratacoes()
    {
        var contratacoes = await _contratacaoService.ListarContratacoesAsync();
        return Ok(contratacoes);
    }

    /// <summary>
    /// Obter contratação por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContratacaoResponse>> ObterContratacao(Guid id)
    {
        var contratacao = await _contratacaoService.ObterContratacaoPorIdAsync(id);
        if (contratacao == null)
            return NotFound();

        return Ok(contratacao);
    }

    /// <summary>
    /// Cancelar contratação
    /// </summary>
    [HttpPut("{id}/cancelar")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContratacaoResponse>> CancelarContratacao(Guid id)
    {
        try
        {
            var contratacao = await _contratacaoService.CancelarContratacaoAsync(id);
            return Ok(contratacao);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Suspender contratação
    /// </summary>
    [HttpPut("{id}/suspender")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContratacaoResponse>> SuspenderContratacao(Guid id)
    {
        try
        {
            var contratacao = await _contratacaoService.SuspenderContratacaoAsync(id);
            return Ok(contratacao);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Reativar contratação suspensa
    /// </summary>
    [HttpPut("{id}/reativar")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContratacaoResponse>> ReativarContratacao(Guid id)
    {
        try
        {
            var contratacao = await _contratacaoService.ReativarContratacaoAsync(id);
            return Ok(contratacao);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
