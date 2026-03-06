using FoodCampus.Application.Common.Interfaces;
using FoodCampus.Application.DTOs;
using FoodCampus.Application.Services;
using FoodCampus.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FoodCampus.ConsoleApp;

public class Program
{
    public static async Task Main(string[] args)
    {
        // Composición Root
        using IHost host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                // Configuración de conexión para Somee.com
                string connectionString = "Server=FoodCampus.mssql.somee.com;Database=FoodCampus;User Id=examen123_SQLLogin_1;Password=oorxwxlkyq;TrustServerCertificate=True;";

                // Registro de Repositorios
                services.AddScoped<IRestauranteRepository>(sp => new RestauranteRepository(connectionString));
                services.AddScoped<IPedidoRepository>(sp => new PedidoRepository(connectionString));
                services.AddScoped<IPlatilloRepository>(sp => new PlatilloRepository(connectionString));

                // Registro de Servicios de Aplicación
                services.AddScoped<RestauranteService>();
                services.AddScoped<PedidoService>();
                services.AddScoped<PlatilloService>();
                
                // NOTA: En una implementación real, aquí se llamaría a un método de extensión de Infrastructure
                // services.AddInfrastructure(connectionString);
            })
            .Build();

        var restauranteService = host.Services.GetRequiredService<RestauranteService>();
        var pedidoService = host.Services.GetRequiredService<PedidoService>();
        var platilloService = host.Services.GetRequiredService<PlatilloService>();

        await RunMenu(restauranteService, pedidoService, platilloService);
    }

    private static async Task RunMenu(RestauranteService restauranteService, PedidoService pedidoService, PlatilloService platilloService)
    {
        bool salir = false;

        while (!salir)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("       FOODCAMPUS - DELIVERY UNI        ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine("1. Registrar Restaurante");
            Console.WriteLine("2. Ver Restaurantes");
            Console.WriteLine("3. Crear Pedido");
            Console.WriteLine("4. Consultar Pedidos por Usuario");
            Console.WriteLine("5. Ver Platillos de Restaurante");
            Console.WriteLine("6. Agregar Platillos de Restaurante");
            Console.WriteLine("7. Salir");
            Console.WriteLine("----------------------------------------");
            Console.Write("Seleccione una opción: ");

            string? opcion = Console.ReadLine();

            try
            {
                switch (opcion)
                {
                    case "1": await RegistrarRestauranteUI(restauranteService, platilloService); break;
                    case "2": await VerRestaurantesUI(restauranteService); break;
                    case "3": await CrearPedidoUI(pedidoService, restauranteService, platilloService); break;
                    case "4": await ConsultarPedidosUI(pedidoService, platilloService, restauranteService); break;
                    case "5": await VerPlatillosUI(platilloService); break;
                    case "6": await AgregarPlatillosUI(platilloService); break;
                    case "7": salir = true; break;
                    default: MostrarError("Opción no válida."); break;
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error: {ex.Message}");
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

    // --- Métodos de Interfaz ---

    private static async Task RegistrarRestauranteUI(RestauranteService restauranteService, PlatilloService platilloService)
    {
        Console.WriteLine("\n--- Nuevo Restaurante ---");
        string nombre = LeerCadenaObligatoria("Nombre: ");
        string especialidad = LeerCadena("Especialidad: ");
        TimeOnly apertura = LeerHora("Hora Apertura (HH:mm): ");
        TimeOnly cierre = LeerHora("Hora Cierre (HH:mm): ");

        var request = new RegistrarRestauranteRequest(nombre, especialidad, apertura, cierre);
        int id = await restauranteService.RegistrarRestauranteAsync(request);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nRestaurante registrado con ID: {id}");
        Console.ResetColor();

        Console.Write("¿Desea agregar platillos a este restaurante ahora? (s/n): ");
        if (Console.ReadLine()?.ToLower() == "s")
        {
            await AgregarPlatillosParaRestaurante(platilloService, id);
        }
    }

    private static async Task AgregarPlatillosUI(PlatilloService service)
    {
        Console.WriteLine("\n--- Agregar Platillos a Restaurante ---");
        int idRestaurante = LeerEntero("Ingrese ID del Restaurante: ");
        await AgregarPlatillosParaRestaurante(service, idRestaurante);
    }

    private static async Task AgregarPlatillosParaRestaurante(PlatilloService service, int idRestaurante)
    {
        bool agregarMas = true;
        while (agregarMas)
        {
            Console.WriteLine($"\n--- Nuevo Platillo para Restaurante ID: {idRestaurante} ---");
            string nombre = LeerCadenaObligatoria("Nombre del Platillo: ");
            decimal precio = LeerDecimal("Precio: ");

            var request = new RegistrarPlatilloRequest(idRestaurante, nombre, precio);
            int idPlatillo = await service.RegistrarPlatilloAsync(request);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Platillo '{nombre}' registrado con ID: {idPlatillo}");
            Console.ResetColor();

            Console.Write("¿Agregar otro platillo? (s/n): ");
            agregarMas = Console.ReadLine()?.ToLower() == "s";
        }
    }

    private static async Task VerRestaurantesUI(RestauranteService service)
    {
        Console.WriteLine("\n--- Catálogo de Restaurantes ---");
        var lista = await service.ConsultarRestaurantesAsync();
        
        foreach (var r in lista)
        {
            Console.WriteLine($"[{r.Id}] {r.Nombre} - {r.Especialidad} ({r.HoraApertura} a {r.HoraCierre})");
        }
    }

    private static async Task VerPlatillosUI(PlatilloService service)
    {
        Console.WriteLine("\n--- Menú de Platillos ---");
        int idRestaurante = LeerEntero("Ingrese ID del Restaurante: ");
        
        var lista = await service.ConsultarPlatillosPorRestauranteAsync(idRestaurante);

        if (!lista.Any())
        {
            Console.WriteLine("No se encontraron platillos para este restaurante (o el ID es incorrecto).");
            return;
        }

        foreach (var p in lista)
        {
            Console.WriteLine($"[ID: {p.Id}] {p.Nombre} - {p.Precio:C}");
        }
    }

    private static async Task CrearPedidoUI(PedidoService pService, RestauranteService rService, PlatilloService platilloService)
    {
        Console.WriteLine("\n--- Crear Nuevo Pedido ---");
        
        // Nueva funcionalidad: Identificar el restaurante
        int idRestaurante = LeerEntero("Ingrese ID del Restaurante al que desea pedir: ");
        var restaurante = await rService.ConsultarRestaurantePorIdAsync(idRestaurante);
        
        if (restaurante == null)
        {
            MostrarError("El restaurante no existe.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nRealizando pedido a: {restaurante.Nombre}");
        Console.ResetColor();

        // Mostrar menú disponible para facilitar la selección
        Console.WriteLine("Menú disponible:");
        var menu = await platilloService.ConsultarPlatillosPorRestauranteAsync(idRestaurante);
        foreach (var p in menu)
        {
            Console.WriteLine($"  - [ID: {p.Id}] {p.Nombre} | Precio: {p.Precio:C}");
        }

        int idUsuario = LeerEntero("\nID Usuario (su ID): ");
        decimal costoEnvio = LeerDecimal("Costo de Envío: ");

        var detalles = new List<DetallePedidoRequest>();
        bool agregarMas = true;

        while (agregarMas)
        {
            int idPlatillo = LeerEntero("ID del Platillo del menú anterior: ");
            
            // Validar que el platillo pertenezca al restaurante (opcional pero recomendado)
            var platilloInfo = menu.FirstOrDefault(x => x.Id == idPlatillo);
            if (platilloInfo == null)
            {
                MostrarError("Ese platillo no pertenece a este restaurante o no existe. Intente de nuevo.");
                continue;
            }

            int cantidad = LeerEntero($"Cantidad de '{platilloInfo.Nombre}': ");
            
            detalles.Add(new DetallePedidoRequest(idPlatillo, cantidad, platilloInfo.Precio));

            Console.Write("¿Agregar otro platillo del mismo restaurante? (s/n): ");
            agregarMas = Console.ReadLine()?.ToLower() == "s";
        }

        if (!detalles.Any())
        {
            MostrarError("No se agregaron platillos al pedido.");
            return;
        }

        var request = new CrearPedidoRequest(idUsuario, costoEnvio, detalles);
        int idPedido = await pService.CrearPedidoAsync(request);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nPedido #{idPedido} creado con éxito para el restaurante '{restaurante.Nombre}'.");
        Console.ResetColor();
    }

    private static async Task ConsultarPedidosUI(PedidoService service, PlatilloService platilloService, RestauranteService restauranteService)
    {
        int idUsuario = LeerEntero("Ingrese ID de Usuario: ");
        var pedidos = await service.ConsultarPedidosPorUsuarioAsync(idUsuario);

        Console.WriteLine($"\n--- Historial de Pedidos (Usuario {idUsuario}) ---");
        
        if (!pedidos.Any())
        {
            Console.WriteLine("No se encontraron pedidos para este usuario.");
            return;
        }

        foreach (var p in pedidos)
        {
            string nombreRestaurante = "Desconocido";
            
            // Intentamos obtener el restaurante a través del primer platillo del pedido
            if (p.Detalles.Any())
            {
                var primerDetalle = p.Detalles.First();
                var platilloInfo = await platilloService.ConsultarPlatilloPorIdAsync(primerDetalle.IdPlatillo);
                if (platilloInfo != null)
                {
                    var restInfo = await restauranteService.ConsultarRestaurantePorIdAsync(platilloInfo.IdRestaurante);
                    if (restInfo != null)
                    {
                        nombreRestaurante = restInfo.Nombre;
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nPedido #{p.IdPedido} | Restaurante: {nombreRestaurante}");
            Console.ResetColor();
            Console.WriteLine($"Fecha: {p.FechaHora} | Total: {p.Total:C} (Envío: {p.CostoEnvio:C})");
            
            foreach (var d in p.Detalles)
            {
                var infoPlatillo = await platilloService.ConsultarPlatilloPorIdAsync(d.IdPlatillo);
                string nombrePlatillo = infoPlatillo?.Nombre ?? $"Platillo {d.IdPlatillo}";
                Console.WriteLine($"  > {nombrePlatillo} | Cant: {d.Cantidad} | Subt: {d.Subtotal:C}");
            }
        }
    }

    // --- Helpers ---

    private static void MostrarError(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\nERROR: {mensaje}");
        Console.ResetColor();
    }

    private static string LeerCadenaObligatoria(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? val = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(val)) return val;
            MostrarError("El campo es obligatorio.");
        }
    }

    private static string LeerCadena(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    private static int LeerEntero(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result)) return result;
            MostrarError("Ingrese un número entero válido.");
        }
    }

    private static decimal LeerDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal result)) return result;
            MostrarError("Ingrese un valor decimal válido.");
        }
    }

    private static TimeOnly LeerHora(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (TimeOnly.TryParse(Console.ReadLine(), out TimeOnly result)) return result;
            MostrarError("Formato de hora inválido (HH:mm).");
        }
    }
}
