using trabajoFinal_2026.Entities;
using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Models.Dtos.Responses;
using trabajoFinal_2026.Repositories.Interfaces;
using trabajoFinal_2026.Services.Interfaces;

namespace trabajoFinal_2026.Services.Implementations;

public class ProductoService:IProductoService
{
    private readonly IProductoRepository _repository;
    private readonly ICategoriaRepository _categoriaRepository;   // para verificar que la categoría sea del dueño

    public ProductoService(IProductoRepository repository, ICategoriaRepository categoriaRepository)
    {
        _repository = repository;
        _categoriaRepository = categoriaRepository;
    }

   
    private ProductoForReadDto ToReadDto(Producto producto)
    {
        return new ProductoForReadDto()
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio,
            Descuento = producto.Descuento,
            PrecioFinal = producto.Precio * (1 - producto.Descuento / 100),
            EsFavorito = producto.EsFavorito,
            HappyHour = producto.HappyHour,
            CategoriaId = producto.CategoriaId
        };
    }

    // ¿La categoría existe y es de este restaurante?
    private bool CategoriaEsDelRestaurante(int categoriaId, int restauranteId)
    {
        var categoria = _categoriaRepository.GetById(categoriaId);
        return categoria != null && categoria.RestauranteId == restauranteId;
    }

    //  Invitado 
    public List<ProductoForReadDto> GetByRestaurante(int restauranteId)
    {
        var productos = _repository.GetByRestaurante(restauranteId);
        return productos.Where(p => p.Habilitado).Select(ToReadDto).ToList();
    }

    public List<ProductoForReadDto> GetByCategoria(int restauranteId, int categoriaId)
    {
        var productos = _repository.GetByCategoria(restauranteId, categoriaId);
        return productos.Where(p => p.Habilitado).Select(ToReadDto).ToList();
    }

    public ProductoForReadDto? GetById(int id)
    {
        var producto = _repository.GetProductById(id);
        if (producto == null || !producto.Habilitado)
        {
            return null;
        }
        return ToReadDto(producto);
    }

    public List<ProductoForReadDto> Getfavourites(int restauranteId)
    {
        var productos = _repository.GetFavoritos(restauranteId);
        return productos.Where(p => p.Habilitado).Select(ToReadDto).ToList();
    }

    public List<ProductoForReadDto> GetCondescuento(int restauranteId)
    {
        var productos = _repository.GetConDescuento(restauranteId);
        return productos.Where(p => p.Habilitado).Select(ToReadDto).ToList();
    }

    // Dueño 
    public ProductoForReadDto? Create(int restauranteId, ProductoForCreateDto productoForCreateDto)
    {
        // No se puede crear un producto en una categoría de otro restaurante
        if (!CategoriaEsDelRestaurante(productoForCreateDto.CategoriaId, restauranteId))
        {
            return null;
        }

        Producto producto = new Producto()
        {
            Nombre = productoForCreateDto.Nombre,
            Descripcion = productoForCreateDto.Descripcion,
            Precio = productoForCreateDto.Precio,
            EsFavorito = productoForCreateDto.EsFavorito,
            Habilitado = productoForCreateDto.Habilitado,
            CategoriaId = productoForCreateDto.CategoriaId,
            RestauranteId = restauranteId   
        };

        Producto creado = _repository.AddProduct(producto);
        return ToReadDto(creado);
    }

    public bool Update(int id, int restauranteId, ProductoForUpdateDto productoForUpdateDto)
    {
        var producto = _repository.GetProductById(id);
        // si no existe, es de otro restaurante, o la categoría nueva no es suya -> no se puede
        if (producto == null || producto.RestauranteId != restauranteId
            || !CategoriaEsDelRestaurante(productoForUpdateDto.CategoriaId, restauranteId))
        {
            return false;
        }

        producto.Nombre = productoForUpdateDto.Nombre;
        producto.Descripcion = productoForUpdateDto.Descripcion;
        producto.Precio = productoForUpdateDto.Precio;
        producto.EsFavorito = productoForUpdateDto.EsFavorito;
        producto.Habilitado = productoForUpdateDto.Habilitado;
        producto.CategoriaId = productoForUpdateDto.CategoriaId;

        _repository.UpdateProduct(producto);
        return true;
    }

    public bool Delete(int id, int restauranteId)
    {
        var producto = _repository.GetProductById(id);
        if (producto == null || producto.RestauranteId != restauranteId)
        {
            return false;
        }
        _repository.DeleteProduct(producto);
        return true;
    }

    
    public bool UpdateDescuento(int id, int restauranteId, DescuentoDto dto)
    {
        var producto = _repository.GetProductById(id);
        if (producto == null || producto.RestauranteId != restauranteId)
        {
            return false;
        }
        producto.Descuento = dto.Descuento;
        _repository.UpdateProduct(producto);
        return true;
    }

    public bool UpdateHappyHour(int id, int restauranteId, HappyHour dto)
    {
        var producto = _repository.GetProductById(id);
        if (producto == null || producto.RestauranteId != restauranteId)
        {
            return false;
        }
        producto.HappyHour = dto.HasHappyHour;
        _repository.UpdateProduct(producto);
        return true;
    }

    // REQUERIMIENTO EXTRA
    public void AumentarPrecios(int restauranteId, AumentoPreciosDto dto)
    {
        var productos = _repository.GetByRestaurante(restauranteId);
        foreach (var producto in productos)
        {
            // Ej: precio 1000 y porcentaje 10 -> 1000 * 1.10 = 1100
            producto.Precio = producto.Precio * (1 + dto.Porcentaje / 100);
            _repository.UpdateProduct(producto);
        }
    }
}
