namespace trabajoFinal_2026.Models.DTOs.Responses;

// Lo que devuelve el login si las credenciales son correctas
public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public int RestauranteId { get; set; }
    public string Nombre { get; set; } = string.Empty;
}
