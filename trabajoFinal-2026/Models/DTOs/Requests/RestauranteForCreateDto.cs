using System.ComponentModel.DataAnnotations;

namespace trabajoFinal_2026.Models.DTOs.Requests;

// Registro de un restaurante nuevo (POST /api/restaurantes)
public class RestauranteForCreateDto
{
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
}
