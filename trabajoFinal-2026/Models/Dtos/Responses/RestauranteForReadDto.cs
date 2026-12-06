namespace trabajoFinal_2026.Models.Dtos.Responses;

public class RestauranteForReadDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
}
