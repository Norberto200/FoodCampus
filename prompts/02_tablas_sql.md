# Prompt 2 -- Tablas SQL

Genera el script SQL Server para las tablas del sistema FoodCampus.

IMPORTANTE:
Usar schema dbo.

TABLAS:

Restaurante
Pedido
DetallePedido

Estructura:

Restaurante
Id INT IDENTITY PRIMARY KEY
Nombre NVARCHAR(100) NOT NULL
Especialidad NVARCHAR(100)
HoraApertura TIME
HoraCierre TIME

Pedido
IdPedido INT IDENTITY PRIMARY KEY
IdUsuario INT NOT NULL
FechaHora DATETIME NOT NULL
CostoEnvio DECIMAL(10,2) CHECK (CostoEnvio >= 0)

DetallePedido
IdDetalle INT IDENTITY PRIMARY KEY
IdPedido INT NOT NULL
IdPlatillo INT NOT NULL
Cantidad INT CHECK (Cantidad > 0)
Subtotal DECIMAL(10,2)

Foreign key:

DetallePedido.IdPedido → Pedido.IdPedido

El script debe ser compatible con SQL Server 2022 Express.
