using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace trabajoFinal_2026.Entities;

[Index(nameof(Email), IsUnique = true)] //aca usamos las data annotations para declarar que valores admite la propiedad.
public class Restaurante
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }

    public List<Categoria> Categorias { get; set; } = new();
    public List<Producto> Productos { get; set; } = new();
}