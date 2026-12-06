using trabajoFinal_2026.Entities;

namespace trabajoFinal_2026.Repositories.Interfaces;

public interface IRestauranteRepository
{
    List<Restaurante> GetAll();
    Restaurante? GetById(int id);
    Restaurante? GetByEmail(string email);
    Restaurante AddRestaurant(Restaurante restaurante);
    void UpdateRestaurant(Restaurante restaurante);
    void DeleteRestaurant(Restaurante restaurante);
}