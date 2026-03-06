namespace FoodCampus.Domain.Entities;

public class DetallePedido
{
    public int IdDetalle { get; set; }
    public int IdPedido { get; set; }
    public int IdPlatillo { get; set; }

    public int Cantidad
    {
        get;
        set
        {
            if (value < 1)
                throw new ArgumentException("La cantidad debe ser mayor que 0.");
            field = value;
        }
    }

    public decimal Subtotal { get; set; }
}
