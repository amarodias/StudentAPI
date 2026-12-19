using StudentAPI.Context;
using StudentAPI.Models;

namespace StudentAPI.Repositories;

public sealed class CursoRepository(AppDbContext context)
    : GenericRepository<Curso>(context), ICursoRepository
{
}
