using StudentAPI.Models;

namespace StudentAPI.Services;

public interface IEstudanteService
{
    Task<IEnumerable<Estudante>> ListarTodosAsync(CancellationToken cancellationToken = default);
    Task<Estudante?> BuscarPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Estudante> CriarAsync(Estudante estudante, CancellationToken cancellationToken = default);
    Task<Estudante?> AtualizarAsync(int id, Estudante estudante, CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default);
}
