using System.ComponentModel.DataAnnotations;

namespace trabajoFinal_2026.Models.DTOs.Requests;

// REQUERIMIENTO EXTRA: PATCH /api/productos/aumento  ->  { "porcentaje": 10 }
public class AumentoPreciosDto
{
    [Range(0.01, 1000)]
    public decimal Porcentaje { get; set; }
}
