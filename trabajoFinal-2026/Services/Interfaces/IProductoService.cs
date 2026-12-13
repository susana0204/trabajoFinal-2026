using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Models.Dtos.Responses;

namespace trabajoFinal_2026.Services.Interfaces;

public interface IProductoService
{
    // Invitado
    List<ProductoForReadDto> GetByRestaurante(int restauranteId);
    List<ProductoForReadDto> GetByCategoria(int restauranteId, int categoriaId);
    ProductoForReadDto? GetById(int id);
    List<ProductoForReadDto> Getfavourites(int restauranteId);
    List<ProductoForReadDto> GetCondescuento(int restauranteId);

    // Dueño 
    ProductoForReadDto? Create(int restauranteId, ProductoForCreateDto productoForCreateDto);
    bool Update(int id, int restauranteId, ProductoForUpdateDto productoForUpdateDto);
    bool Delete(int id, int restauranteId);

    // Dueño: endpoints especiales
    bool UpdateDescuento(int id, int restauranteId, DescuentoDto dto);
    bool UpdateHappyHour(int id, int restauranteId, HappyHour dto);
    void AumentarPrecios(int restauranteId, AumentoPreciosDto dto);   // requerimiento extra
}
