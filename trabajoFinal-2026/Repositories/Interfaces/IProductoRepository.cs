using trabajoFinal_2026.Entities;

namespace trabajoFinal_2026.Repositories.Interfaces;

public interface IProductoRepository
{
    // Productos habilitados de un restaurante. Si viene categoriaId, filtra por esa categoría.
    List<Producto> GetProductosByRestaurante(int restauranteId, int? categoriaId = null);
    List<Producto> GetFavoritos(int restauranteId);
    List<Producto> GetConDescuentoOHappyHour(int restauranteId);
    Producto? GetProductoById(int id);

    // Para el extra de aumento de precios: TODOS los productos del restaurante
    List<Producto> GetTodosLosProductosDelRestaurante(int restauranteId);

    Producto AddProducto(Producto producto);
    void UpdateProducto(Producto producto);
    void UpdateProductos(List<Producto> productos);
    void DeleteProducto(Producto producto);
}
