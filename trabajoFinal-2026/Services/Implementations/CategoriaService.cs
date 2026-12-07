using trabajoFinal_2026.Entities;
using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Models.Dtos.Responses;
using trabajoFinal_2026.Repositories.Interfaces;
using trabajoFinal_2026.Services.Interfaces;

namespace trabajoFinal_2026.Services.Implementations;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }
    public List<CategoriaForReadDto> GetByRestaurante(int restauranteId)
    {
        var categorias  =  _repository.GetByRestaurante(restauranteId);
        return categorias.Select(Categoria => new CategoriaForReadDto
        {
            Id = Categoria.Id,
            Nombre = Categoria.Nombre,
        }).ToList();
    }

    public CategoriaForReadDto? GetById(int id)
    {
        var categorias = _repository.GetById(id);
        if (categorias==null)
        {
            return null;
        }

        return new CategoriaForReadDto()
        {
            Id = categorias.Id,
            Nombre = categorias.Nombre,
        };
    }

    public CategoriaForReadDto Create(int restauranteId, CategoriaForCreateDto categoriaForCreateDto)
    {
        Categoria categoria = new Categoria()
        {
            Nombre = categoriaForCreateDto.Nombre,
            RestauranteId = restauranteId
        };
        _repository.Create(categoria);   // al guardar, la base le pone el Id
        CategoriaForReadDto response = new CategoriaForReadDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
        };
        return response;
    }

    public bool Update(int id, int restauranteId, CategoriaForUpdateDto categoriaForUpdateDto)
    {
        var categoria = _repository.GetById(id);
        // si no existe, o es de otro restaurante, no se puede editar
        if (categoria == null || categoria.RestauranteId != restauranteId)
        {
            return false;
        }

        categoria.Nombre = categoriaForUpdateDto.Nombre;
        _repository.Update(categoria);
        return true;
    }

    public bool Delete(int id, int restauranteId)
    {
        var categoria = _repository.GetById(id);
        // si no existe, o es de otro restaurante, no se puede borrar
        if (categoria is null || categoria.RestauranteId != restauranteId)
        {
            return false;
        }
        _repository.Delete(categoria);
        return true;

    }
}