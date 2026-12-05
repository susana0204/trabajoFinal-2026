using trabajoFinal_2026.Data;
using trabajoFinal_2026.Entities;
using trabajoFinal_2026.Repositories.Interfaces;

namespace trabajoFinal_2026.Repositories.Implementations;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public CategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Categoria> GetCategoriasByRestaurante(int restauranteId)
    {
        return _context.Categorias
            .Where(c => c.RestauranteId == restauranteId)
            .OrderBy(c => c.Nombre)
            .ToList();
    }

    public Categoria? GetCategoriaById(int id)
    {
        return _context.Categorias.FirstOrDefault(c => c.Id == id);
    }

    public Categoria AddCategoria(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        _context.SaveChanges();
        return categoria;
    }

    public void UpdateCategoria(Categoria categoria)
    {
        _context.Categorias.Update(categoria);
        _context.SaveChanges();
    }

    public void DeleteCategoria(Categoria categoria)
    {
        // En cascada se borran también los productos de esta categoría
        _context.Categorias.Remove(categoria);
        _context.SaveChanges();
    }
}
