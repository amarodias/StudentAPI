using StudentAPI.Models;

namespace StudentAPI.Services;

public interface IDisciplinaService
{
    Task<IEnumerable<Disciplina>> ListarDisciplinaAsync(CancellationToken cancellationToken = default);
    Task<Disciplina?> ObterPeloIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Disciplina> CriarAsync(Disciplina disciplina, CancellationToken cancellationToken = default);
    Task<Disciplina?> AtualizarAsync(int id, Disciplina disciplina, CancellationToken cancellationToken = default);
    Task<bool> DeletarAsync(int id, CancellationToken cancellationToken = default);
}
