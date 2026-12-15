 using System.ComponentModel.DataAnnotations;

namespace trabajoFinal_2026.Models.Dtos.Requests;

public class AumentoPreciosDto
{
    [Range(0.01, 1000, ErrorMessage = "El porcentaje tiene que ser mayor a 0.")]
    public decimal Porcentaje { get; set; }  
}
