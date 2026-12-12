using System.ComponentModel.DataAnnotations;
namespace trabajoFinal_2026.Models.Dtos.Requests;

public class RestauranteForUpdateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "La dirección no puede superar los 150 caracteres.")]
    public string? Direccion { get; set; }

    [Phone(ErrorMessage = "El teléfono no es válido.")]
    public string? Telefono { get; set; }
}
