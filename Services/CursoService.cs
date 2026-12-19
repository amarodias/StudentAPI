using StudentAPI.Models;
using StudentAPI.Repositories;

namespace StudentAPI.Services;

public sealed class CursoService : ICursoService
{
    private readonly ICursoRepository _cursoRepository;

    public CursoService(ICursoRepository cursoRepository)
    {
        _cursoRepository = cursoRepository;
    }

    public async Task<IEnumerable<Curso>> ListarCursosAsync(CancellationToken cancellationToken = default)
    {
        return await _cursoRepository.FindAll(cancellationToken);
    }

    public Task<Curso?> ObterCursoPeloIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _cursoRepository.Find(id, cancellationToken);
    }

    public async Task<Curso> CriarAsync(Curso curso, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(curso);
        return await _cursoRepository.Create(curso, cancellationToken);
    }

    public async Task<Curso?> AtualizarAsync(int id, Curso curso, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(curso);
        if (id != curso.Id)
        {
            return null;
        }

        return await _cursoRepository.Update(id, curso, cancellationToken);
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _cursoRepository.Delete(id, cancellationToken);
    }
}
