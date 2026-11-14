using Microsoft.EntityFrameworkCore;
using StudentAPI.Context;
using StudentAPI.Models;

namespace StudentAPI.Services;

public sealed class MatriculaService : IMatriculaService
{
    private readonly AppDbContext _context;

    public MatriculaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Matricula>> ListarMatriculasAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Matriculas.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<Matricula?> ObterPeloIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Matriculas.AsNoTracking()
            .FirstOrDefaultAsync(matricula => matricula.Id == id, cancellationToken);
    }

    public async Task<Matricula> CriarAsync(Matricula matricula, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(matricula);
        await _context.Matriculas.AddAsync(matricula, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return matricula;
    }

    public async Task<Matricula?> AtualizarAsync(int id, Matricula matricula, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(matricula);
        if (id != matricula.Id)
        {
            return null;
        }

        var matriculaExistente = await _context.Matriculas
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (matriculaExistente is null)
        {
            return null;
        }

        matriculaExistente.Estado = matricula.Estado;
        matriculaExistente.EstudanteId = matricula.EstudanteId;
        matriculaExistente.DisciplinaId = matricula.DisciplinaId;
        await _context.SaveChangesAsync(cancellationToken);
        return matriculaExistente;
    }

    public async Task<bool> DeletarAsync(int id, CancellationToken cancellationToken = default)
    {
        var matricula = await _context.Matriculas
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (matricula is null)
        {
            return false;
        }

        _context.Matriculas.Remove(matricula);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
