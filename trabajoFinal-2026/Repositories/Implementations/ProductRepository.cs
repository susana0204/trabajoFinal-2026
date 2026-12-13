using trabajoFinal_2026.Data;
using trabajoFinal_2026.Entities;
using trabajoFinal_2026.Repositories.Interfaces;

namespace trabajoFinal_2026.Repositories.Implementations;

public class ProductRepository:IProductoRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context) // constructor (recibe la conexion a la base)
    {
        _context = context;
    }

    // Menú: todos los productos de un restaurante
    public List<Producto> GetByRestaurante(int restauranteId)
    {
        return _context.Productos.Where(p => p.RestauranteId == restauranteId).ToList();
    }

    // Detalle: un producto por su Id (null si no existe)
    public Producto? GetProductById(int id)
    {
        return _context.Productos.FirstOrDefault(p => p.Id == id);
    }

    // Filtro: los productos de una categoría
    public List<Producto> GetByCategoria(int restauranteId, int categoriaId) //filtramos los productos por categoria, solo de ese restaurante.
    {
        return _context.Productos.Where(p => p.RestauranteId == restauranteId && p.CategoriaId == categoriaId).ToList();
    }

    // Los favoritos de un restaurante
    public List<Producto> GetFavoritos(int restauranteId)
    {
        return _context.Productos
            .Where(p => p.RestauranteId == restauranteId && p.EsFavorito)
            .ToList();
    }

    // Los que tienen descuento o happy hour
    public List<Producto> GetConDescuento(int restauranteId)
    {
        return _context.Productos
            .Where(p => p.RestauranteId == restauranteId && (p.Descuento > 0 || p.HappyHour))
            .ToList();
    }

    public Producto AddProduct(Producto product)
    {
        _context.Productos.Add(product);
        _context.SaveChanges();
        return product;
    }

    public void UpdateProduct(Producto product)
    {
        _context.Productos.Update(product);
        _context.SaveChanges();
    }

    public void DeleteProduct(Producto product)
    {
        _context.Productos.Remove(product);
        _context.SaveChanges();
    }
}
