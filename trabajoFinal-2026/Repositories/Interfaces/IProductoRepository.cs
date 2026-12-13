using trabajoFinal_2026.Entities;

namespace trabajoFinal_2026.Repositories.Interfaces;

public interface IProductoRepository
{
    List<Producto> GetByRestaurante(int restauranteId); 
    Producto? GetProductById(int id);
    List<Producto> GetByCategoria(int restauranteId, int categoriaId);         
    List<Producto> GetFavoritos(int restauranteId);          
    List<Producto> GetConDescuento(int restauranteId);
    Producto AddProduct(Producto product); 
    void UpdateProduct(Producto product); 
    void DeleteProduct(Producto product);
}