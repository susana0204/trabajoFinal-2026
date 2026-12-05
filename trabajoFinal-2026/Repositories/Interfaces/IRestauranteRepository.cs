using trabajoFinal_2026.Entities;

namespace trabajoFinal_2026.Repositories.Interfaces;

public interface IRestauranteRepository
{
    List<Restaurante> GetAllRestaurantes();
    Restaurante? GetRestauranteById(int id);
    Restaurante? GetRestauranteByEmail(string email);
    bool EmailExists(string email);
    Restaurante AddRestaurante(Restaurante restaurante);
    void UpdateRestaurante(Restaurante restaurante);
    void DeleteRestaurante(Restaurante restaurante);
}
