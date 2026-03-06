namespace FoodCampus.Domain.Entities;

public class Restaurante
{
    public int Id { get; set; }

    public required string Nombre
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre del restaurante es obligatorio.");
            field = value;
        }
    }

    public string? Especialidad { get; set; }
    public TimeOnly HoraApertura { get; set; }
    public TimeOnly HoraCierre { get; set; }

    public bool EstaAbierto(TimeOnly horaActual) => 
        horaActual >= HoraApertura && horaActual <= HoraCierre;
}
