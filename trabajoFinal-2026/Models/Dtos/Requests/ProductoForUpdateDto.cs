using System.ComponentModel.DataAnnotations;

namespace trabajoFinal_2026.Models.Dtos.Requests;

public class ProductoForUpdateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "La descripción no puede superar los 300 caracteres.")]
    public string? Descripcion { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que cero.")]
    public decimal Precio { get; set; }

    public bool EsFavorito { get; set; }
    public bool Habilitado { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Tenés que indicar una categoría.")]
    public int CategoriaId { get; set; }

}

