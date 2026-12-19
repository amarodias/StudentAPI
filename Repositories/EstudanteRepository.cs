using StudentAPI.Context;
using StudentAPI.Models;

namespace StudentAPI.Repositories;

public sealed class EstudanteRepository(AppDbContext context)
    : GenericRepository<Estudante>(context), IEstudanteRepository
{
}
