namespace trabajoFinal_2026.Models.DTOs.Responses;

// NO tiene Password ni Email: nunca se exponen
public class RestauranteForReadDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
}
