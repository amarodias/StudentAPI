using System;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Context;
using StudentAPI.Models;

namespace StudentAPI.Repositories;


public class EstudanteRepository {

    private readonly AppDbContext _context;

    public EstudanteRepository(AppDbContext context) 
    { 
    _context = context;

    }

    public async Task<IEnumerable<Estudante>> FindAll()
    {
        return await _context.Estudantes.ToListAsync();
    }

    public async Task<Estudante?> Find(int id)
    {
        return await _context.Estudantes.FirstOrDefaultAsync(e=> e.Id == id);
    }
    public async Task <Estudante?> Create(Estudante estudante)
    {
        await _context.Estudantes.AddAsync(estudante);
        await _context.SaveChangesAsync();
        return estudante;
    }
    public async Task <Estudante?> Update(int id, Estudante estudante)
    {
     if(id != estudante.Id) return null;
     _context.Entry(estudante).State = Microsoft.EntityFrameworkCore.EntityState.Modified; 
     await _context.SaveChangesAsync(); 
     return estudante;
    }

    public async Task <bool> Delete(int id)
    {
        var e = await _context.Estudantes.FirstOrDefaultAsync(e=> e.Id == id);
        if(e is null) return false;
        _context.Remove(e);
        await _context.SaveChangesAsync();
        return true;
    }



}
