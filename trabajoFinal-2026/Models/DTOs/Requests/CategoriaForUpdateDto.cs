using System.ComponentModel.DataAnnotations;

namespace trabajoFinal_2026.Models.DTOs.Requests;

// El RestauranteId NO viene acá: se toma del token del usuario logueado
public class CategoriaForUpdateDto
{
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;
}
