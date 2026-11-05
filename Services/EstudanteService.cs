using System;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Context;
using StudentAPI.Models;
using StudentAPI.Repositories;

namespace StudentAPI.Services;

public class EstudanteService : IEstudanteService
{
    private readonly IEstudanteRepository _estudanteRepository;
    public EstudanteService(IEstudanteRepository estudanteRepository)
    {
        _estudanteRepository = estudanteRepository;
    }

    public Task<Estudante?> AtualizarAsync(int id, Estudante estudante)
    {
        if (estudante == null)
            return Task.FromResult<Estudante?>(null);

        return Task.FromResult<Estudante?>(estudante);
    }

    public Task<Estudante?> BuscarPorIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Estudante?> CriarAsync(Estudante estudante)
    {
        throw new NotImplementedException();
    }

    public Task<bool> EliminarAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<Estudante>> ListarTodosAsync()
    {
        return await _estudanteRepository.FindAll();
    }
}
