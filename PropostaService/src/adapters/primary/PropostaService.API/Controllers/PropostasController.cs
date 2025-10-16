using Microsoft.AspNetCore.Mvc;
using PropostaService.Application.DTO;
using PropostaService.Application.Interfaces;

namespace PropostaService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropostasController : ControllerBase
{
    private readonly IPropostaService _propostaService;

    public PropostasController(IPropostaService propostaService)
    {
        _propostaService = propostaService;
    }

    /// <summary>
    /// Criar uma nova proposta de seguro
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PropostaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PropostaResponse>> CriarProposta([FromBody] CriarPropostaRequest request)
    {
        try
        {
            var proposta = await _propostaService.CriarPropostaAsync(request);
            return CreatedAtAction(nameof(ObterProposta), new { id = proposta.Id }, proposta);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Listar todas as propostas
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PropostaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PropostaResponse>>> ListarPropostas()
    {
        var propostas = await _propostaService.ListarPropostasAsync();
        return Ok(propostas);
    }

    /// <summary>
    /// Obter proposta por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PropostaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PropostaResponse>> ObterProposta(Guid id)
    {
        var proposta = await _propostaService.ObterPropostaPorIdAsync(id);
        if (proposta == null)
            return NotFound();

        return Ok(proposta);
    }

    /// <summary>
    /// Aprovar proposta
    /// </summary>
    [HttpPut("{id}/aprovar")]
    [ProducesResponseType(typeof(PropostaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PropostaResponse>> AprovarProposta(Guid id)
    {
        try
        {
            var proposta = await _propostaService.AprovarPropostaAsync(id);
            return Ok(proposta);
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
    /// Rejeitar proposta
    /// </summary>
    [HttpPut("{id}/rejeitar")]
    [ProducesResponseType(typeof(PropostaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PropostaResponse>> RejeitarProposta(Guid id)
    {
        try
        {
            var proposta = await _propostaService.RejeitarPropostaAsync(id);
            return Ok(proposta);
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

