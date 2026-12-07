using Microsoft.EntityFrameworkCore;
using trabajoFinal_2026.Entities;

namespace trabajoFinal_2026.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<Restaurante> Restaurantes { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Producto> Productos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurante>().HasData(
            new Restaurante { Id = 1, Nombre = "La Mira Bar", Email = "lamirabar@gmail.com", Password = "AQAAAAIAAYagAAAAEDNG0oZEuN4Z+9NKYAYSnYOvxifCiiFY4N3Alk98BjO+O+HWhw+fIGBAotjlb7sprA==" /* hash de "lamira1234" */, Direccion = "calle 123", Telefono = "341222333444" });
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Entradas", RestauranteId = 1 },
            new Categoria { Id = 2, Nombre = "Platos Principales", RestauranteId = 1 }, 
            new Categoria { Id = 3, Nombre = "Bebidas", RestauranteId= 1});
        modelBuilder.Entity<Producto>().HasData(
            new Producto { Id = 1, Nombre = "Empanadas", Descripcion= "empanadas de carne al horno", Precio = 5000m, EsFavorito = true, CategoriaId = 1, RestauranteId = 1},
            new Producto { Id = 2, Nombre = "Ñoquis", Descripcion = "Ñoquis de papa con salsa a elección", Precio = 10000m, Descuento = 15, CategoriaId = 2, RestauranteId = 1 },
            new Producto { Id = 3, Nombre = "Cerveza Tirada", Descripcion = "Pinta 500ml con cerveza rubia, roja o negra", Precio = 3500m, HappyHour = true, CategoriaId = 3, RestauranteId = 1 });


    }

}
