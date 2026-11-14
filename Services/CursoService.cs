using Microsoft.EntityFrameworkCore;
using StudentAPI.Context;
using StudentAPI.Models;

namespace StudentAPI.Services;

public sealed class CursoService : ICursoService
{
    private readonly AppDbContext _context;

    public CursoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Curso>> ListarCursosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Cursos.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<Curso?> ObterCursoPeloIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Cursos.AsNoTracking()
            .FirstOrDefaultAsync(curso => curso.Id == id, cancellationToken);
    }

    public async Task<Curso> CriarAsync(Curso curso, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(curso);
        await _context.Cursos.AddAsync(curso, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return curso;
    }

    public async Task<Curso?> AtualizarAsync(int id, Curso curso, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(curso);
        if (id != curso.Id)
        {
            return null;
        }

        var cursoExistente = await _context.Cursos
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (cursoExistente is null)
        {
            return null;
        }

        cursoExistente.Nome = curso.Nome;
        cursoExistente.Descricao = curso.Descricao;
        await _context.SaveChangesAsync(cancellationToken);
        return cursoExistente;
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        var curso = await _context.Cursos.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (curso is null)
        {
            return false;
        }

        _context.Cursos.Remove(curso);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
