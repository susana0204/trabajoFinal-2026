using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using trabajoFinal_2026.Data;
using trabajoFinal_2026.Repositories.Implementations;
using trabajoFinal_2026.Repositories.Interfaces;
using trabajoFinal_2026.Services.Implementations;
using trabajoFinal_2026.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);
//como el api validar los tokens

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,// ¿lo emitió mi API?
            ValidateAudience = true,// ¿es para mi API?
            ValidateIssuerSigningKey = true, // ¿la firma es válida? (nadie lo alteró)
            ValidIssuer = builder.Configuration["Authentication:Issuer"],
            ValidAudience = builder.Configuration["Authentication:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration["Authentication:SecretForKey"]))
        };
    });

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
// Swagger con el botón "Authorize" para pegar el token (adaptado a Swashbuckle 10 / .NET 10)
builder.Services.AddSwaggerGen(setupAction =>
{
    setupAction.AddSecurityDefinition("MenuDigitalApiBearerAuth", new OpenApiSecurityScheme()
    {
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        Description = "Acá pegar el token generado al loguearse."
    });

    setupAction.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("MenuDigitalApiBearerAuth", document)] = []
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();// el orden es muy importante !!!
app.MapControllers();

app.Run();