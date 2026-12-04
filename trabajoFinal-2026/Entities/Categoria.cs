using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace trabajoFinal_2026.Entities;

public class Categoria
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public int RestauranteId { get; set; }

    [ForeignKey("RestauranteId")]
    public Restaurante Restaurante { get; set; } = null!;

    public List<Producto> Productos { get; set; } = new();
}