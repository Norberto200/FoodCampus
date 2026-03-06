# Prompt 7 -- Dependency Injection

Genera la configuración de Dependency Injection para el sistema FoodCampus.

Usar:

Host.CreateDefaultBuilder
Microsoft.Extensions.Hosting
IServiceCollection

Registrar los repositorios:

IRestauranteRepository
IPedidoRepository

Inyectar el connection string en los repositorios.

El sistema debe poder ejecutarse con dotnet run desde la consola.