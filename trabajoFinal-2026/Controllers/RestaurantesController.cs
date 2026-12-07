using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Services.Interfaces;

namespace trabajoFinal_2026.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantesController : ControllerBase
{
    private readonly IRestauranteService _service;

    // El service llega por inyección de dependencias 
    public RestaurantesController(IRestauranteService service)
    {
        _service = service;
    }

    // GET api/restaurantes
    [HttpGet]
    public IActionResult GetAll()
    {
        var restaurantes = _service.GetAll();
        return Ok(restaurantes);
    }

    // GET api/restaurantes/5
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var restaurante = _service.GetById(id);
        if (restaurante == null)
        {
            return NotFound();
        }
        return Ok(restaurante);
    }

    // POST api/restaurantes(registro)
    [HttpPost]
    public IActionResult Addrestaurante(RestauranteForCreateDto dto)
    {
        var created = _service.Registrar(dto);
        if (created == null)
        {
            return Conflict("Ya existe un restaurante con ese email.");
        }
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // ---------- Dueño (con sesión): solo SU propia cuenta ----------

    // Lee el Id del restaurante logueado desde el token (la claim que pusimos en el login)
    private int GetRestauranteIdDelToken()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "restauranteId");
        return int.Parse(claim!.Value);
    }

    // PUT api/restaurantes/me
    [Authorize]
    [HttpPut("me")]
    public IActionResult UpdateRestaurante(RestauranteForUpdateDto dto)
    {
        int id = GetRestauranteIdDelToken();
        if (!_service.Update(id, dto))
        {
            return NotFound();
        }
        return NoContent();
    }

    // DELETE api/restaurantes/me
    [Authorize]
    [HttpDelete("me")]
    public IActionResult DeleteRestaurante()
    {
        int id = GetRestauranteIdDelToken();
        if (!_service.Delete(id))
        {
            return NotFound();
        }
        return NoContent();
    }
}
