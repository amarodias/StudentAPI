using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models;
using StudentAPI.Services;

namespace StudentAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class MatriculaController : ControllerBase
{
    private readonly IMatriculaService _matriculaService;
    private readonly ILogger<MatriculaController> _logger;

    public MatriculaController(IMatriculaService matriculaService, ILogger<MatriculaController> logger)
    {
        _matriculaService = matriculaService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Matricula>>> Get(CancellationToken cancellationToken)
    {
        return Ok(await _matriculaService.ListarMatriculasAsync(cancellationToken));
    }

    [HttpGet("{id:int}", Name = "ObterMatricula")]
    public async Task<ActionResult<Matricula>> Get(int id, CancellationToken cancellationToken)
    {
        var matricula = await _matriculaService.ObterPeloIdAsync(id, cancellationToken);
        if (matricula is null)
        {
            _logger.LogWarning("Matrícula {MatriculaId} não encontrada.", id);
            return NotFound("Matrícula não encontrada.");
        }

        return Ok(matricula);
    }

    [HttpPost]
    public async Task<ActionResult<Matricula>> Post([FromBody] Matricula matricula, CancellationToken cancellationToken)
    {
        var novaMatricula = await _matriculaService.CriarAsync(matricula, cancellationToken);
        _logger.LogInformation("Matrícula {MatriculaId} criada.", novaMatricula.Id);
        return CreatedAtRoute("ObterMatricula", new { id = novaMatricula.Id }, novaMatricula);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Matricula>> Put(int id, [FromBody] Matricula matricula, CancellationToken cancellationToken)
    {
        if (id != matricula.Id)
        {
            return BadRequest("O ID do percurso deve corresponder ao ID da matrícula.");
        }

        var matriculaAtualizada = await _matriculaService.AtualizarAsync(id, matricula, cancellationToken);
        if (matriculaAtualizada is null)
        {
            _logger.LogWarning("Não foi possível atualizar a matrícula {MatriculaId}: não encontrada.", id);
            return NotFound("Matrícula não encontrada.");
        }

        return Ok(matriculaAtualizada);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _matriculaService.DeletarAsync(id, cancellationToken))
        {
            _logger.LogWarning("Não foi possível remover a matrícula {MatriculaId}: não encontrada.", id);
            return NotFound("Matrícula não encontrada.");
        }

        _logger.LogInformation("Matrícula {MatriculaId} removida.", id);
        return NoContent();
    }
}
