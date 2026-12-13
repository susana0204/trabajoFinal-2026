using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using trabajoFinal_2026.Entities;
using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Services.Interfaces;

namespace trabajoFinal_2026.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantesController : ControllerBase
{
    private readonly IRestauranteService _service;
    private readonly ICategoriaService _categoriaService;
    private readonly IProductoService _productoService;
    
    // Los services llegan por inyección de dependencias
    public RestaurantesController(IRestauranteService service, ICategoriaService categoriaService,
        IProductoService productoService)
    {
        _service = service;
        _categoriaService = categoriaService;
        _productoService = productoService;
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

    [HttpGet("{id}/menu")]
    public IActionResult GetMenu(int id)
    {
        var restaurante = _service.GetById(id);
        if (restaurante == null)
        {
            return NotFound();
        }

        return Ok(_productoService.GetByRestaurante(id));
    }

    [HttpGet("{id}/categorias")]
    public IActionResult GetCategorias(int id)
    {
        var restaurante = _service.GetById(id);
        if (restaurante == null)
        {
            return NotFound();
        }

        return Ok(_categoriaService.GetByRestaurante(id));
    }

    [HttpGet("{id}/productos/favoritos")]
    public IActionResult GetFavoritos(int id)
    {
        var restaurante = _service.GetById(id);
        if (restaurante == null)
        {
            return NotFound();
        }

        return Ok(_productoService.Getfavourites(restaurante.Id));

    }

    [HttpGet("{id}/productos/descuentos")]
    public IActionResult GetConDescuento(int id)
    {
        var restaurante = _service.GetById(id);
        if (restaurante == null)
        {
            return NotFound();
        }

        return Ok(_productoService.GetCondescuento(restaurante.Id));
    }

    [HttpGet("{id}/productos")]
    public IActionResult GetProductos(int id, int? categoriaId)// debido q puede venir un numero de catagoria o nada entonces usamos ? 
    {
        var restaurante = _service.GetById(id);
        if (restaurante == null)
        {
            return NotFound();
        }
        if (categoriaId == null)
        {
            return Ok(_productoService.GetByRestaurante(id));
        }
        return Ok(_productoService.GetByCategoria(id, categoriaId.Value));
        
    }




// Lee el Id del restaurante logueado desde el token 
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
