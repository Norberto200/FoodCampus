namespace FoodCampus.Domain.Entities;

public class Pedido
{
    public int IdPedido { get; set; }
    public int IdUsuario { get; set; }
    public DateTime FechaHora { get; set; } = DateTime.Now;

    public decimal CostoEnvio
    {
        get;
        set
        {
            if (value < 0)
                throw new ArgumentException("El costo de envío no puede ser negativo.");
            field = value;
        }
    }

    public List<DetallePedido> Detalles { get; set; } = [];

    public decimal Total => CostoEnvio + Detalles.Sum(d => d.Subtotal);
}
