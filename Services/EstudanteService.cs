using System;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Context;
using StudentAPI.Models;
using StudentAPI.Repositories;

namespace StudentAPI.Services;

/*

    Task<IEnumerable<Estudante>> FindAll();
    Task<Estudante?> Find(int id);
    Task<Estudante?> Create(Estudante estudante);
    Task<Estudante?> Update(int id, Estudante estudante);
    Task<bool> Delete(int id); 

*/

public class EstudanteService : IEstudanteService
{
    private readonly IEstudanteRepository _estudanteRepository;
    public EstudanteService(IEstudanteRepository estudanteRepository)
    {
        _estudanteRepository = estudanteRepository;
    }

    public Task<Estudante?> AtualizarAsync(int id, Estudante estudante)
    {
        return Task.FromResult<Estudante?>(estudante);
    }

    public async Task<Estudante?> BuscarPorIdAsync(int id)
    {
        return  await _estudanteRepository.Find(id);
    }

    public async Task<Estudante?> CriarAsync(Estudante estudante)
    {
        return await _estudanteRepository.Create(estudante);
    }

    public async Task<bool> EliminarAsync(int id)
    {
        return await _estudanteRepository.Delete(id);
    }

    public async Task<IEnumerable<Estudante>> ListarTodosAsync()
    {
        return await _estudanteRepository.FindAll();
    }
}
