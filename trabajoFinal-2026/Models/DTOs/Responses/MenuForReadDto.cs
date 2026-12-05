namespace trabajoFinal_2026.Models.DTOs.Responses;

// El menú de un restaurante, agrupado por categoría (GET /api/restaurantes/{id}/menu)
public class MenuForReadDto
{
    public RestauranteForReadDto Restaurante { get; set; } = null!;
    public List<CategoriaMenuDto> Categorias { get; set; } = new();
}

public class CategoriaMenuDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public List<ProductoForReadDto> Productos { get; set; } = new();
}
