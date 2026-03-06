# Prompt 1 -- Contexto del proyecto

Actúa como un arquitecto senior de software especializado en .NET, Clean Architecture, SQL Server y Dapper.

Vamos a construir un sistema llamado FoodCampus.

FoodCampus es una aplicación de consola en .NET que simula un sistema de pedidos de comida para campus universitarios.

El proyecto debe implementar Clean Architecture con las siguientes capas:

src/
FoodCampus.Domain
FoodCampus.Application
FoodCampus.Infrastructure
FoodCampus.Console

Dependencias permitidas:

Domain → ninguna
Application → Domain
Infrastructure → Application
Console → Application

Persistencia:

Usar Dapper con Microsoft.Data.SqlClient.

La aplicación debe poder ejecutarse con:

dotnet run

La base de datos ya existe en SQL Server remoto (Somee).
