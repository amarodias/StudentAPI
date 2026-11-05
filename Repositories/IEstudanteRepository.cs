using StudentAPI.Models;

public interface IEstudanteRepository
{
    Task<IEnumerable<Estudante>> FindAll();
    Task<Estudante?> Find(int id);
    Task<Estudante?> Create(Estudante estudante);
    Task<Estudante?> Update(int id, Estudante estudante);
    Task<bool> Delete(int id); 
}