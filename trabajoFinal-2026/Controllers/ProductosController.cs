using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Services.Interfaces;

namespace trabajoFinal_2026.Controllers;

// CONTROLLER (el "mozo"): recibe el pedido HTTP, le pide al service y elige el código de respuesta.
// No tiene lógica de negocio ni habla con la base: eso es del Service y del Repository (arquitectura CSR).
[ApiController]                
[Route("api/[controller]")]     
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    
    public ProductosController(IProductoService service)
    {
        _service = service;
    }

    
    private int GetRestauranteIdDelToken()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "restauranteId");
        return int.Parse(claim!.Value);
    }

    
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var producto = _service.GetById(id);
        if (producto == null)
        {
            return NotFound("Producto no encontrado");
        }
        return Ok(producto);   // devuelve un DTO (ProductoForReadDto), nunca la entidad
    }

   
    [Authorize]
    [HttpPost]
    public IActionResult Create(ProductoForCreateDto dto)
    {
        int restauranteId = GetRestauranteIdDelToken();
        var created = _service.Create(restauranteId, dto);
        if (created == null)
        {
            return BadRequest("La categoría no existe o no es de tu restaurante.");
        }
        
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    
    [Authorize]
    [HttpPut("{id}")]
    public IActionResult Update(int id, ProductoForUpdateDto dto)
    {
        int restauranteId = GetRestauranteIdDelToken();
        if (!_service.Update(id, restauranteId, dto))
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

   
    // Se usa PATCH (y no PUT) porque modifican UNA PARTE del producto, no el producto entero.
    
    [Authorize]
    [HttpPatch("{id}/descuento")]
    public IActionResult UpdateDescuento(int id, DescuentoDto dto)
    {
        if (dto.Descuento < 0 || dto.Descuento > 100)
        {
            return BadRequest("El descuento tiene que estar entre 0 y 100.");
        }
        int restauranteId = GetRestauranteIdDelToken();
        if (!_service.UpdateDescuento(id, restauranteId, dto))
        {
            return NotFound();
        }
        return NoContent();
    }

    
    [Authorize]
    [HttpPatch("{id}/happy-hour")]
    public IActionResult UpdateHappyHour(int id, HappyHour dto)
    {
        int restauranteId = GetRestauranteIdDelToken();
        if (!_service.UpdateHappyHour(id, restauranteId, dto))
        {
            return NotFound();
        }
        return NoContent();
    }

    //  REQUERIMIENTO EXTRA
    
    [Authorize]
    [HttpPatch("aumento-precios")]
    public IActionResult AumentarPrecios(AumentoPreciosDto dto)
    {
        if (dto.Porcentaje <= 0)
        {
            return BadRequest("El porcentaje tiene que ser mayor a 0.");
        }
        int restauranteId = GetRestauranteIdDelToken();
        _service.AumentarPrecios(restauranteId, dto);
        return NoContent();
    }
}
