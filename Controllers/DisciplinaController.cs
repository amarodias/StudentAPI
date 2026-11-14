using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models;
using StudentAPI.Services;

namespace StudentAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class DisciplinaController : ControllerBase
{
    private readonly IDisciplinaService _disciplinaService;
    private readonly ILogger<DisciplinaController> _logger;

    public DisciplinaController(IDisciplinaService disciplinaService, ILogger<DisciplinaController> logger)
    {
        _disciplinaService = disciplinaService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Disciplina>>> Get(CancellationToken cancellationToken)
    {
        return Ok(await _disciplinaService.ListarDisciplinaAsync(cancellationToken));
    }

    [HttpGet("{id:int}", Name = "ObterDisciplina")]
    public async Task<ActionResult<Disciplina>> Get(int id, CancellationToken cancellationToken)
    {
        var disciplina = await _disciplinaService.ObterPeloIdAsync(id, cancellationToken);
        if (disciplina is null)
        {
            _logger.LogWarning("Disciplina {DisciplinaId} não encontrada.", id);
            return NotFound("Disciplina não encontrada.");
        }

        return Ok(disciplina);
    }

    [HttpPost]
    public async Task<ActionResult<Disciplina>> Post([FromBody] Disciplina disciplina, CancellationToken cancellationToken)
    {
        var novaDisciplina = await _disciplinaService.CriarAsync(disciplina, cancellationToken);
        _logger.LogInformation("Disciplina {DisciplinaId} criada.", novaDisciplina.Id);
        return CreatedAtRoute("ObterDisciplina", new { id = novaDisciplina.Id }, novaDisciplina);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Disciplina>> Put(int id, [FromBody] Disciplina disciplina, CancellationToken cancellationToken)
    {
        if (id != disciplina.Id)
        {
            return BadRequest("O ID do percurso deve corresponder ao ID da disciplina.");
        }

        var disciplinaAtualizada = await _disciplinaService.AtualizarAsync(id, disciplina, cancellationToken);
        if (disciplinaAtualizada is null)
        {
            _logger.LogWarning("Não foi possível atualizar a disciplina {DisciplinaId}: não encontrada.", id);
            return NotFound("Disciplina não encontrada.");
        }

        return Ok(disciplinaAtualizada);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _disciplinaService.DeletarAsync(id, cancellationToken))
        {
            _logger.LogWarning("Não foi possível remover a disciplina {DisciplinaId}: não encontrada.", id);
            return NotFound("Disciplina não encontrada.");
        }

        _logger.LogInformation("Disciplina {DisciplinaId} removida.", id);
        return NoContent();
    }
}
