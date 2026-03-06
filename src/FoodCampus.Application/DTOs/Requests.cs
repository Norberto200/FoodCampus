namespace FoodCampus.Application.DTOs;

public record RegistrarRestauranteRequest(
    string Nombre, 
    string? Especialidad, 
    TimeOnly HoraApertura, 
    TimeOnly HoraCierre);

public record RegistrarPlatilloRequest(
    int IdRestaurante,
    string Nombre,
    decimal Precio);

public record DetallePedidoRequest(
    int IdPlatillo, 
    int Cantidad, 
    decimal PrecioUnitario);

public record CrearPedidoRequest(
    int IdUsuario, 
    decimal CostoEnvio, 
    List<DetallePedidoRequest> Detalles);
