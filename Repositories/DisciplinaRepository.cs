using StudentAPI.Context;
using StudentAPI.Models;

namespace StudentAPI.Repositories;

public sealed class DisciplinaRepository(AppDbContext context)
    : GenericRepository<Disciplina>(context), IDisciplinaRepository
{
}
