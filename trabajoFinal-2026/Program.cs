using Microsoft.EntityFrameworkCore;
using trabajoFinal_2026.Data;
using trabajoFinal_2026.Repositories.Implementations;
using trabajoFinal_2026.Repositories.Interfaces;
using trabajoFinal_2026.Services.Implementations;
using trabajoFinal_2026.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Base de datos: registramos el DbContext en el contenedor de inyección de dependencias
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IProductoRepository, ProductRepository>();
builder.Services.AddScoped<IRestauranteRepository, RestauranteRepository>();//registrando en el repository para el programa seba que hay repostory q puede usar
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IRestauranteService, RestaurantService>();
//"cuando alguien pida ICategoriaService, dale un CategoriaService
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Interfaz de Swagger para probar la API, leyendo el documento OpenAPI
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Menu API v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();