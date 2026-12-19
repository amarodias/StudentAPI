using StudentAPI.Context;
using StudentAPI.Models;

namespace StudentAPI.Repositories;

public sealed class MatriculaRepository(AppDbContext context)
    : GenericRepository<Matricula>(context), IMatriculaRepository
{
}
