using trabajoFinal_2026.Entities;

namespace trabajoFinal_2026.Repositories.Interfaces;

public interface ICategoriaRepository
{
    List<Categoria> GetByRestaurante(int restauranteId);
    Categoria? GetById(int id);
    void Create(Categoria categoria);
    void Update(Categoria categoria);
    void Delete(Categoria categoria);
    
}