using System.ComponentModel.DataAnnotations;

namespace trabajoFinal_2026.Models.DTOs.Requests;

// El dueño edita su propia cuenta (PUT /api/restaurantes/me)
public class RestauranteForUpdateDto
{
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
}
