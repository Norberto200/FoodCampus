namespace FoodCampus.Infrastructure.Persistence.Models;

public class PlatilloModel
{
    public int Id { get; set; }
    public int IdRestaurante { get; set; }
    public string Nombre { get; set; } = null!;
    public decimal Precio { get; set; }
    public bool Activo { get; set; }
}
