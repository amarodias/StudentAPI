using StudentAPI.Models;
using StudentAPI.Repositories;

namespace StudentAPI.Services;

public sealed class EstudanteService : IEstudanteService
{
    private readonly IEstudanteRepository _estudanteRepository;

    public EstudanteService(IEstudanteRepository estudanteRepository)
    {
        _estudanteRepository = estudanteRepository;
    }

    public Task<IEnumerable<Estudante>> ListarTodosAsync(CancellationToken cancellationToken = default)
    {
        return _estudanteRepository.FindAll(cancellationToken);
    }

    public Task<Estudante?> BuscarPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _estudanteRepository.Find(id, cancellationToken);
    }

    public Task<Estudante> CriarAsync(Estudante estudante, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(estudante);
        return _estudanteRepository.Create(estudante, cancellationToken);
    }

    public Task<Estudante?> AtualizarAsync(int id, Estudante estudante, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(estudante);

        if (id != estudante.Id)
        {
            return Task.FromResult<Estudante?>(null);
        }

        return _estudanteRepository.Update(id, estudante, cancellationToken);
    }

    public Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        return _estudanteRepository.Delete(id, cancellationToken);
    }
}
