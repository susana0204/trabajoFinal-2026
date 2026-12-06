namespace trabajoFinal_2026.Models.Dtos.Requests;

public class ProductoForCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public bool EsFavorito { get; set; }
    public bool Habilitado { get; set; } = true;
    public int CategoriaId { get; set; }
}
