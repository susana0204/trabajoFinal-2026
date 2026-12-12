using System.ComponentModel.DataAnnotations;

namespace trabajoFinal_2026.Models.Dtos.Requests;

public class DescuentoDto
{
    [Range(0, 100, ErrorMessage = "El descuento tiene que estar entre 0 y 100.")]
    public decimal Descuento { get; set; }   // porcentaje de 0 a 100
}
