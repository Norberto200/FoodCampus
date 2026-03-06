namespace FoodCampus.Infrastructure.Persistence.Models;

public class RestauranteModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Especialidad { get; set; }
    public TimeSpan HoraApertura { get; set; }
    public TimeSpan HoraCierre { get; set; }
    public DateTime FechaCreacion { get; set; }
}
