using Microsoft.EntityFrameworkCore.Query;
using trabajoFinal_2026.Data;
using trabajoFinal_2026.Entities;
using trabajoFinal_2026.Repositories.Interfaces;

namespace trabajoFinal_2026.Repositories.Implementations;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;
    public CategoriaRepository(AppDbContext context) // constructor (recibe la conexion/la cajita que guarda)
    {
        _context = context;
    }
    public List<Categoria> GetByRestaurante(int restauranteId)
    {
        return _context.Categorias.Where(c => c.RestauranteId == restauranteId).ToList();
    }

    public Categoria? GetById(int id)
    {
        return _context.Categorias.FirstOrDefault(c => c.Id == id);
    }

    public void Create(Categoria categoria)
    {
       _context.Categorias.Add(categoria);
       _context.SaveChanges();
    }

    public void Update(Categoria categoria)
    {
        _context.Categorias.Update(categoria);
        _context.SaveChanges();
    }

    public void Delete(Categoria categoria)
    {   
        _context.Categorias.Remove(categoria);
        _context.SaveChanges();
        
    }
}