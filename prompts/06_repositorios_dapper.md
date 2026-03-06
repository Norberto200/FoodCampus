# Prompt 6 -- Repositorios con Dapper

Genera las implementaciones de repositorios usando Dapper.

Estas clases deben estar en la capa Infrastructure.

Requisitos:

Usar Microsoft.Data.SqlClient
Usar Dapper
Usar async/await
Usar using var connection

La conexión debe usar SQL Server remoto en Somee.

Connection string:

Server=FoodCampus.mssql.somee.com;
Database=FoodCampus;
User Id=examen123_SQLLogin_1;
Password=VARIABLE;
TrustServerCertificate=True;
Encrypt=False;

IMPORTANTE:

Todas las consultas SQL deben usar el schema dbo.

Ejemplo:

SELECT * FROM dbo.Restaurante

INSERT INTO dbo.Restaurante (...)

Para obtener el ID insertado usar:

SELECT CAST(SCOPE_IDENTITY() as int)

Los repositorios deben usar constructores que reciban connectionString.