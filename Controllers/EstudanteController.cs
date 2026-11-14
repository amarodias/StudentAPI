using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models;
using StudentAPI.Services;

namespace StudentAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class EstudanteController : ControllerBase
{
    private readonly IEstudanteService _estudanteService;
    private readonly ILogger<EstudanteController> _logger;

    public EstudanteController(
        IEstudanteService estudanteService,
        ILogger<EstudanteController> logger)
    {
        _estudanteService = estudanteService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Estudante>>> Get(CancellationToken cancellationToken)
    {
        var estudantes = await _estudanteService.ListarTodosAsync(cancellationToken);
        return Ok(estudantes);
    }

    [HttpGet("{id:int}", Name = "GetEstudante")]
    public async Task<ActionResult<Estudante>> Get(int id, CancellationToken cancellationToken)
    {
        var estudante = await _estudanteService.BuscarPorIdAsync(id, cancellationToken);
        if (estudante is null)
        {
            _logger.LogWarning("Estudante {EstudanteId} não encontrado.", id);
            return NotFound("Estudante não encontrado.");
        }

        return Ok(estudante);
    }

    [HttpPost]
    public async Task<ActionResult<Estudante>> Post(
        [FromBody] Estudante estudante,
        CancellationToken cancellationToken)
    {
        if (estudante is null)
        {
            return BadRequest("Dados inválidos.");
        }

        var estudanteCriado = await _estudanteService.CriarAsync(estudante, cancellationToken);
        _logger.LogInformation("Estudante {EstudanteId} criado.", estudanteCriado.Id);

        return CreatedAtRoute("GetEstudante", new { id = estudanteCriado.Id }, estudanteCriado);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Estudante>> Put(
        int id,
        [FromBody] Estudante estudante,
        CancellationToken cancellationToken)
    {
        if (estudante is null)
        {
            return BadRequest("Dados inválidos.");
        }

        if (id != estudante.Id)
        {
            return BadRequest("O ID do percurso deve corresponder ao ID do estudante.");
        }

        var estudanteAtualizado = await _estudanteService.AtualizarAsync(id, estudante, cancellationToken);
        if (estudanteAtualizado is null)
        {
            _logger.LogWarning("Não foi possível atualizar o estudante {EstudanteId}: não encontrado.", id);
            return NotFound("Estudante não encontrado.");
        }

        return Ok(estudanteAtualizado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var removido = await _estudanteService.EliminarAsync(id, cancellationToken);
        if (!removido)
        {
            _logger.LogWarning("Não foi possível remover o estudante {EstudanteId}: não encontrado.", id);
            return NotFound("Estudante não encontrado.");
        }

        _logger.LogInformation("Estudante {EstudanteId} removido.", id);
        return NoContent();
    }
}
