using StudentAPI.Models;

namespace StudentAPI.Services;

public interface IMatriculaService
{
    Task<IEnumerable<Matricula>> ListarMatriculasAsync(CancellationToken cancellationToken = default);
    Task<Matricula?> ObterPeloIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Matricula> CriarAsync(Matricula matricula, CancellationToken cancellationToken = default);
    Task<Matricula?> AtualizarAsync(int id, Matricula matricula, CancellationToken cancellationToken = default);
    Task<bool> DeletarAsync(int id, CancellationToken cancellationToken = default);
}
