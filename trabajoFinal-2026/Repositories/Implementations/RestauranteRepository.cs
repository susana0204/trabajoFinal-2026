using trabajoFinal_2026.Data;
using trabajoFinal_2026.Entities;
using trabajoFinal_2026.Repositories.Interfaces;

namespace trabajoFinal_2026.Repositories.Implementations;

public class RestauranteRepository : IRestauranteRepository
{
    private readonly AppDbContext _context;
    public RestauranteRepository(AppDbContext context) // constructor (recibe la conexion/la cajita que guarda)
    {
        _context = context;
    }
    public List<Restaurante> GetAll()
    {
        return _context.Restaurantes.ToList();
    }

    public Restaurante? GetById(int id)
    {
        return _context.Restaurantes.FirstOrDefault(p => p.Id == id);
    }

    public Restaurante? GetByEmail(string email)
    {
        return _context.Restaurantes.FirstOrDefault(p => p.Email == email);
    }

    public Restaurante AddRestaurant(Restaurante restaurante)
    {
        _context.Restaurantes.Add(restaurante);
        _context.SaveChanges();
        return restaurante;
    }

    public void UpdateRestaurant(Restaurante restaurante)
    {
      _context.Restaurantes.Update(restaurante);
      _context.SaveChanges();
    }

    public void DeleteRestaurant(Restaurante restaurante)
    {
        _context.Restaurantes.Remove(restaurante);
        _context.SaveChanges();
    }
}

