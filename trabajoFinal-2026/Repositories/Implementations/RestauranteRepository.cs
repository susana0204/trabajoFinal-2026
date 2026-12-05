using trabajoFinal_2026.Data;
using trabajoFinal_2026.Entities;
using trabajoFinal_2026.Repositories.Interfaces;

namespace trabajoFinal_2026.Repositories.Implementations;

// Igual que en la práctica, pero en vez de una List<> estática usamos la base de datos con EF.
// Es la ÚNICA capa que usa el DbContext.
public class RestauranteRepository : IRestauranteRepository
{
    private readonly AppDbContext _context;

    // El DbContext llega por inyección de dependencias (registrado en Program.cs)
    public RestauranteRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Restaurante> GetAllRestaurantes()
    {
        return _context.Restaurantes.ToList();
    }

    public Restaurante? GetRestauranteById(int id)
    {
        return _context.Restaurantes.FirstOrDefault(r => r.Id == id);
    }

    public Restaurante? GetRestauranteByEmail(string email)
    {
        return _context.Restaurantes.FirstOrDefault(r => r.Email == email);
    }

    public bool EmailExists(string email)
    {
        return _context.Restaurantes.Any(r => r.Email == email);
    }

    public Restaurante AddRestaurante(Restaurante restaurante)
    {
        _context.Restaurantes.Add(restaurante);
        _context.SaveChanges();   // acá se hace el INSERT y se completa el Id
        return restaurante;
    }

    public void UpdateRestaurante(Restaurante restaurante)
    {
        _context.Restaurantes.Update(restaurante);
        _context.SaveChanges();
    }

    public void DeleteRestaurante(Restaurante restaurante)
    {
        // En cascada se borran también sus categorías y productos
        _context.Restaurantes.Remove(restaurante);
        _context.SaveChanges();
    }
}
