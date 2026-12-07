using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Models.Dtos.Responses;

namespace trabajoFinal_2026.Services.Interfaces;

public interface ICategoriaService
{
    List<CategoriaForReadDto> GetByRestaurante(int restauranteId);                       
    CategoriaForReadDto? GetById(int id);                                               
    CategoriaForReadDto Create(int restauranteId, CategoriaForCreateDto categoriaForCreateDto);
    bool Update(int id, int restauranteId, CategoriaForUpdateDto categoriaForUpdateDto);
    bool Delete(int id, int restauranteId);
}
