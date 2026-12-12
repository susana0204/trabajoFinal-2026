using System.ComponentModel.DataAnnotations;

namespace trabajoFinal_2026.Models.Dtos.Requests;

public class CategoriaForCreateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
}