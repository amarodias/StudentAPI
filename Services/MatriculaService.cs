using StudentAPI.Models;
using StudentAPI.Repositories;

namespace StudentAPI.Services;

public sealed class MatriculaService : IMatriculaService
{
    private readonly IMatriculaRepository _matriculaRepository;

    public MatriculaService(IMatriculaRepository matriculaRepository)
    {
        _matriculaRepository = matriculaRepository;
    }

    public async Task<IEnumerable<Matricula>> ListarMatriculasAsync(CancellationToken cancellationToken = default)
    {
        return await _matriculaRepository.FindAll(cancellationToken);
    }

    public Task<Matricula?> ObterPeloIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _matriculaRepository.Find(id, cancellationToken);
    }

    public async Task<Matricula> CriarAsync(Matricula matricula, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(matricula);
        return await _matriculaRepository.Create(matricula, cancellationToken);
    }

    public async Task<Matricula?> AtualizarAsync(int id, Matricula matricula, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(matricula);
        if (id != matricula.Id)
        {
            return null;
        }

        return await _matriculaRepository.Update(id, matricula, cancellationToken);
    }

    public async Task<bool> DeletarAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _matriculaRepository.Delete(id, cancellationToken);
    }
}
