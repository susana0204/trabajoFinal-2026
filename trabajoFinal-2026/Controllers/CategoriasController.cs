using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Services.Interfaces;

namespace trabajoFinal_2026.Controllers;
[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    

    // El service llega por inyección de dependencias 
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var categoria = _service.GetById(id);
        if (categoria == null)
        {
            return NotFound();
        }
        return Ok(categoria);
    }

    private int GetRestauranteIdDelToken()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "restauranteId");
        return int.Parse(claim!.Value);
    }
    [Authorize]
    [HttpPost]
    public IActionResult Create(CategoriaForCreateDto dto)
    {
        int restauranteId = GetRestauranteIdDelToken();   // el dueño logueado
        var created = _service.Create(restauranteId, dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize]
    [HttpPut("{id}")]
    public IActionResult Update(int id, CategoriaForUpdateDto categoriaForUpdateDto)
    {
        int restauranteId = GetRestauranteIdDelToken();
        if (!_service.Update(id,restauranteId,categoriaForUpdateDto))
        {
            return NotFound();
        }
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        int restauranteId = GetRestauranteIdDelToken();
        if (!_service.Delete(id, restauranteId))
        {
            return NotFound();
        }
        return NoContent();
    }
}