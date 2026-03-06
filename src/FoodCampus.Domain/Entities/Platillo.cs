namespace FoodCampus.Domain.Entities;

public class Platillo
{
    public int Id { get; set; }
    public int IdRestaurante { get; set; }
    
    public required string Nombre
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre del platillo es obligatorio.");
            field = value;
        }
    }

    public decimal Precio
    {
        get;
        set
        {
            if (value < 0)
                throw new ArgumentException("El precio no puede ser negativo.");
            field = value;
        }
    }

    public bool Activo { get; set; } = true;
}
