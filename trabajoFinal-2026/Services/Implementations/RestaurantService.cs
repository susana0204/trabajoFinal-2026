using Microsoft.AspNetCore.Identity;
using trabajoFinal_2026.Entities;
using trabajoFinal_2026.Models.Dtos.Requests;
using trabajoFinal_2026.Models.Dtos.Responses;
using trabajoFinal_2026.Repositories.Interfaces;
using trabajoFinal_2026.Services.Interfaces;

namespace trabajoFinal_2026.Services.Implementations;

public class RestaurantService : IRestauranteService
{
    private readonly IRestauranteRepository _repository;
    private readonly PasswordHasher<Restaurante> _passwordHasher = new PasswordHasher<Restaurante>();
    public RestaurantService(IRestauranteRepository repository)
    {
        _repository = repository;
    }

    // Convierte la entidad en DTO (SIN Password ni Email)
    private RestauranteForReadDto ToReadDto(Restaurante r)
    {
        return new RestauranteForReadDto
        {
            Id = r.Id,
            Nombre = r.Nombre,
            Direccion = r.Direccion,
            Telefono = r.Telefono
        };
    }
    public List<RestauranteForReadDto> GetAll()
    {
        var restaurantes = _repository.GetAll();
        return restaurantes.Select(ToReadDto).ToList();
    }

    public RestauranteForReadDto? GetById(int id)
    {
        var restaurante = _repository.GetById(id);
        if (restaurante == null)
        {
            return null;
        }
        return ToReadDto(restaurante);
    }

    public RestauranteForReadDto? Registrar(RestauranteForCreateDto dto)
    {
        if (_repository.GetByEmail(dto.Email) != null)
        {
            return null;
        }

        var restaurante = new Restaurante
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            Direccion = dto.Direccion,
            Telefono = dto.Telefono
        };
        restaurante.Password = _passwordHasher.HashPassword(restaurante, dto.Password);//la contraseña del restaurante es el hash de la contraseña que mandó el usuario
        Restaurante creado = _repository.AddRestaurant(restaurante);
        return ToReadDto( creado);
        
    }

    public RestauranteForReadDto? Login(LoginDto dto)
    {
        var restaurante = _repository.GetByEmail(dto.Email);
        if (restaurante == null)
        {
            return null;
        }
        var resultado  = _passwordHasher.VerifyHashedPassword(restaurante, restaurante.Password,dto.Password);
        if (resultado == PasswordVerificationResult.Failed)
        {
            return null;
        }
        return ToReadDto(restaurante);
    }

    public bool Update(int id, RestauranteForUpdateDto dto)
    {
        var restaurante = _repository.GetById(id);
        if (restaurante == null)
        {
            return false;
        }
        restaurante.Nombre = dto.Nombre;
        restaurante.Direccion = dto.Direccion;
        restaurante.Telefono = dto.Telefono;
        _repository.UpdateRestaurant(restaurante);
        return true;
    }

    public bool Delete(int id)

    {
        var restaurante = _repository.GetById(id);
        if (restaurante == null)
        {
            return false;
        }
        _repository.DeleteRestaurant(restaurante);
        return true;
    }
}