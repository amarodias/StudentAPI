using Microsoft.EntityFrameworkCore;
using StudentAPI.Context;
using StudentAPI.Models;

namespace StudentAPI.Repositories;

public sealed class EstudanteRepository : IEstudanteRepository
{
    private readonly AppDbContext _context;

    public EstudanteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Estudante>> FindAll(CancellationToken cancellationToken = default)
    {
        return await _context.Estudantes
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task<Estudante?> Find(int id, CancellationToken cancellationToken = default)
    {
        return _context.Estudantes
            .AsNoTracking()
            .FirstOrDefaultAsync(estudante => estudante.Id == id, cancellationToken);
    }

    public async Task<Estudante> Create(Estudante estudante, CancellationToken cancellationToken = default)
    {
        await _context.Estudantes.AddAsync(estudante, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return estudante;
    }

    public async Task<Estudante?> Update(int id, Estudante estudante, CancellationToken cancellationToken = default)
    {
        var estudanteExistente = await _context.Estudantes
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (estudanteExistente is null)
        {
            return null;
        }

        estudanteExistente.Nome = estudante.Nome;
        estudanteExistente.Email = estudante.Email;
        estudanteExistente.Telefone = estudante.Telefone;
        estudanteExistente.CursoId = estudante.CursoId;

        await _context.SaveChangesAsync(cancellationToken);
        return estudanteExistente;
    }

    public async Task<bool> Delete(int id, CancellationToken cancellationToken = default)
    {
        var estudante = await _context.Estudantes
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (estudante is null)
        {
            return false;
        }

        _context.Estudantes.Remove(estudante);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
