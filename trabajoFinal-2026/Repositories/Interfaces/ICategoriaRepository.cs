using trabajoFinal_2026.Entities;

namespace trabajoFinal_2026.Repositories.Interfaces;

public interface ICategoriaRepository
{
    List<Categoria> GetCategoriasByRestaurante(int restauranteId);
    Categoria? GetCategoriaById(int id);
    Categoria AddCategoria(Categoria categoria);
    void UpdateCategoria(Categoria categoria);
    void DeleteCategoria(Categoria categoria);
}
