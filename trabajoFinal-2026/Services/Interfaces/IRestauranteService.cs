using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Models.Dtos.Responses;

namespace trabajoFinal_2026.Services.Interfaces;

public interface IRestauranteService
{
    // Invitado
    List<RestauranteForReadDto> GetAll();
    RestauranteForReadDto? GetById(int id);
    RestauranteForReadDto? Registrar(RestauranteForCreateDto dto);   // null si el email ya existe
    RestauranteForReadDto? Login(LoginDto dto);                      // null si email o contraseña están mal

    // Dueño (su propia cuenta)
    bool Update(int id, RestauranteForUpdateDto dto);
    bool Delete(int id);
}
