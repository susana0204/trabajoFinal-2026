using Microsoft.EntityFrameworkCore;
using trabajoFinal_2026.Data;
using trabajoFinal_2026.Entities;
using trabajoFinal_2026.Repositories.Interfaces;

namespace trabajoFinal_2026.Repositories.Implementations;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;

    public ProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    // Consulta base: productos habilitados de un restaurante, con su Categoria cargada.
    // Include = trae la Categoria en la misma consulta (JOIN), para poder mostrar su nombre.
    private IQueryable<Producto> HabilitadosDe(int restauranteId)
    {
        return _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.RestauranteId == restauranteId && p.Habilitado);
    }

    public List<Producto> GetProductosByRestaurante(int restauranteId, int? categoriaId = null)
    {
        var query = HabilitadosDe(restauranteId);

        if (categoriaId != null)
        {
            query = query.Where(p => p.CategoriaId == categoriaId);
        }

        return query.OrderBy(p => p.Nombre).ToList();
    }

    public List<Producto> GetFavoritos(int restauranteId)
    {
        return HabilitadosDe(restauranteId).Where(p => p.EsFavorito).ToList();
    }

    public List<Producto> GetConDescuentoOHappyHour(int restauranteId)
    {
        return HabilitadosDe(restauranteId).Where(p => p.Descuento > 0 || p.HappyHour).ToList();
    }

    public Producto? GetProductoById(int id)
    {
        return _context.Productos
            .Include(p => p.Categoria)
            .FirstOrDefault(p => p.Id == id);
    }

    public List<Producto> GetTodosLosProductosDelRestaurante(int restauranteId)
    {
        return _context.Productos.Where(p => p.RestauranteId == restauranteId).ToList();
    }

    public Producto AddProducto(Producto producto)
    {
        _context.Productos.Add(producto);
        _context.SaveChanges();
        return producto;
    }

    public void UpdateProducto(Producto producto)
    {
        _context.Productos.Update(producto);
        _context.SaveChanges();
    }

    public void UpdateProductos(List<Producto> productos)
    {
        _context.Productos.UpdateRange(productos);
        _context.SaveChanges();   // un solo SaveChanges = se guardan todos juntos o ninguno
    }

    public void DeleteProducto(Producto producto)
    {
        _context.Productos.Remove(producto);
        _context.SaveChanges();
    }
}
