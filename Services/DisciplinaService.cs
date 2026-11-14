using Microsoft.EntityFrameworkCore;
using StudentAPI.Context;
using StudentAPI.Models;

namespace StudentAPI.Services;

public sealed class DisciplinaService : IDisciplinaService
{
    private readonly AppDbContext _context;

    public DisciplinaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Disciplina>> ListarDisciplinaAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Disciplinas.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<Disciplina?> ObterPeloIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Disciplinas.AsNoTracking()
            .FirstOrDefaultAsync(disciplina => disciplina.Id == id, cancellationToken);
    }

    public async Task<Disciplina> CriarAsync(Disciplina disciplina, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(disciplina);
        await _context.Disciplinas.AddAsync(disciplina, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return disciplina;
    }

    public async Task<Disciplina?> AtualizarAsync(int id, Disciplina disciplina, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(disciplina);
        if (id != disciplina.Id)
        {
            return null;
        }

        var disciplinaExistente = await _context.Disciplinas
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (disciplinaExistente is null)
        {
            return null;
        }

        disciplinaExistente.Nome = disciplina.Nome;
        disciplinaExistente.CursoId = disciplina.CursoId;
        await _context.SaveChangesAsync(cancellationToken);
        return disciplinaExistente;
    }

    public async Task<bool> DeletarAsync(int id, CancellationToken cancellationToken = default)
    {
        var disciplina = await _context.Disciplinas
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (disciplina is null)
        {
            return false;
        }

        _context.Disciplinas.Remove(disciplina);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
