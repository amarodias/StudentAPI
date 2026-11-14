using StudentAPI.Models;

namespace StudentAPI.Repositories;

public interface IEstudanteRepository
{
    Task<IEnumerable<Estudante>> FindAll(CancellationToken cancellationToken = default);
    Task<Estudante?> Find(int id, CancellationToken cancellationToken = default);
    Task<Estudante> Create(Estudante estudante, CancellationToken cancellationToken = default);
    Task<Estudante?> Update(int id, Estudante estudante, CancellationToken cancellationToken = default);
    Task<bool> Delete(int id, CancellationToken cancellationToken = default);
}
