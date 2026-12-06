namespace trabajoFinal_2026.Models.Dtos.Responses;

public class ProductoForReadDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public decimal Descuento { get; set; }      // porcentaje de 0 a 100
    public decimal PrecioFinal { get; set; }    // precio con el descuento aplicado (lo calcula el service)
    public bool EsFavorito { get; set; }
    public bool HappyHour { get; set; }
    public int CategoriaId { get; set; }
}
