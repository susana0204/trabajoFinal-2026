
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Services.Interfaces;

namespace trabajoFinal_2026.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IRestauranteService _restauranteService;
    private readonly IConfiguration _config;   // para leer el appsettings.json

    public AuthController(IRestauranteService restauranteService, IConfiguration config)
    {
        _restauranteService = restauranteService;
        _config = config;
    }

    [HttpPost("login")]
    public ActionResult Login(LoginDto loginDto)
    {
        // 1. Verificamos credenciales (lo hace el service)
        var restaurante = _restauranteService.Login(loginDto); //con este va al RestaurantSerive (ir a implementación)
        if (restaurante is null)
        {
            return Unauthorized("Email o contraseña incorrectos."); // el email no existe o la contraseña está mal
        }

        // 2. Las claims: lo que "anotamos" adentro del token
        var claims = new List<Claim>
        {
            new Claim("restauranteId", restaurante.Id.ToString()),
            new Claim("nombre", restaurante.Nombre)
        };

        // 3. Firmamos el token con la clave secreta
        var securityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_config["Authentication:SecretForKey"]!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Authentication:Issuer"],
            audience: _config["Authentication:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: credentials);

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new { AccessToken = jwt });
    }
}