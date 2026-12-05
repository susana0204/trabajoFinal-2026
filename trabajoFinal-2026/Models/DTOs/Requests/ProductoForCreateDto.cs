using System.ComponentModel.DataAnnotations;

namespace trabajoFinal_2026.Models.DTOs.Requests;

// Descuento y HappyHour NO están acá: la consigna pide que tengan su propio endpoint
public class ProductoForCreateDto
{
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Range(0.01, 100000000)]
    public decimal Precio { get; set; }

    public bool EsFavorito { get; set; }
    public bool Habilitado { get; set; } = true;

    [Range(1, int.MaxValue)]
    public int CategoriaId { get; set; }
}
