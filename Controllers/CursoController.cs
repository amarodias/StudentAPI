using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models;
using StudentAPI.Services;

namespace StudentAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class CursoController : ControllerBase
{
    private readonly ICursoService _cursoService;
    private readonly ILogger<CursoController> _logger;

    public CursoController(ICursoService cursoService, ILogger<CursoController> logger)
    {
        _cursoService = cursoService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Curso>>> Get(CancellationToken cancellationToken)
    {
        return Ok(await _cursoService.ListarCursosAsync(cancellationToken));
    }

    [HttpGet("{id:int}", Name = "ObterCurso")]
    public async Task<ActionResult<Curso>> Get(int id, CancellationToken cancellationToken)
    {
        var curso = await _cursoService.ObterCursoPeloIdAsync(id, cancellationToken);
        if (curso is null)
        {
            _logger.LogWarning("Curso {CursoId} não encontrado.", id);
            return NotFound("Curso não encontrado.");
        }

        return Ok(curso);
    }

    [HttpPost]
    public async Task<ActionResult<Curso>> Post([FromBody] Curso curso, CancellationToken cancellationToken)
    {
        var novoCurso = await _cursoService.CriarAsync(curso, cancellationToken);
        _logger.LogInformation("Curso {CursoId} criado.", novoCurso.Id);
        return CreatedAtRoute("ObterCurso", new { id = novoCurso.Id }, novoCurso);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Curso>> Put(int id, [FromBody] Curso curso, CancellationToken cancellationToken)
    {
        if (id != curso.Id)
        {
            return BadRequest("O ID do percurso deve corresponder ao ID do curso.");
        }

        var cursoAtualizado = await _cursoService.AtualizarAsync(id, curso, cancellationToken);
        if (cursoAtualizado is null)
        {
            _logger.LogWarning("Não foi possível atualizar o curso {CursoId}: não encontrado.", id);
            return NotFound("Curso não encontrado.");
        }

        return Ok(cursoAtualizado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _cursoService.EliminarAsync(id, cancellationToken))
        {
            _logger.LogWarning("Não foi possível remover o curso {CursoId}: não encontrado.", id);
            return NotFound("Curso não encontrado.");
        }

        _logger.LogInformation("Curso {CursoId} removido.", id);
        return NoContent();
    }
}
