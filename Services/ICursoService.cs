using StudentAPI.Models;

namespace StudentAPI.Services;

public interface ICursoService
{
    Task<IEnumerable<Curso>> ListarCursosAsync(CancellationToken cancellationToken = default);
    Task<Curso?> ObterCursoPeloIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Curso> CriarAsync(Curso curso, CancellationToken cancellationToken = default);
    Task<Curso?> AtualizarAsync(int id, Curso curso, CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default);
}
