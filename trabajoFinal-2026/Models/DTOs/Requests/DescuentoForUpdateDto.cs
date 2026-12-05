using System.ComponentModel.DataAnnotations;

namespace trabajoFinal_2026.Models.DTOs.Requests;

// PATCH /api/productos/{id}/descuento
public class DescuentoForUpdateDto
{
    [Range(0, 100)]
    public decimal Descuento { get; set; }
}
