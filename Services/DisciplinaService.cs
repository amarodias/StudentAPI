using StudentAPI.Models;
using StudentAPI.Repositories;

namespace StudentAPI.Services;

public sealed class DisciplinaService : IDisciplinaService
{
    private readonly IDisciplinaRepository _disciplinaRepository;

    public DisciplinaService(IDisciplinaRepository disciplinaRepository)
    {
        _disciplinaRepository = disciplinaRepository;
    }

    public async Task<IEnumerable<Disciplina>> ListarDisciplinaAsync(CancellationToken cancellationToken = default)
    {
        return await _disciplinaRepository.FindAll(cancellationToken);
    }

    public Task<Disciplina?> ObterPeloIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _disciplinaRepository.Find(id, cancellationToken);
    }

    public async Task<Disciplina> CriarAsync(Disciplina disciplina, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(disciplina);
        return await _disciplinaRepository.Create(disciplina, cancellationToken);
    }

    public async Task<Disciplina?> AtualizarAsync(int id, Disciplina disciplina, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(disciplina);
        if (id != disciplina.Id)
        {
            return null;
        }

        return await _disciplinaRepository.Update(id, disciplina, cancellationToken);
    }

    public async Task<bool> DeletarAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _disciplinaRepository.Delete(id, cancellationToken);
    }
}
