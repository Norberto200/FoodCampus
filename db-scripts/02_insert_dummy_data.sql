/*
==============================================================================
SISTEMA: FoodCampus - University Delivery
OBJETIVO: Inserción de Datos de Prueba (Dummy Data Corregido)
==============================================================================
*/

-- 1. USUARIOS (Estudiantes de prueba)
INSERT INTO dbo.Usuario (Nombre, Email) VALUES 
('Juan Perez', 'juan.perez@universidad.edu'),
('Maria Garcia', 'maria.garcia@universidad.edu'),
('Carlos Lopez', 'carlos.lopez@universidad.edu');

-- 2. RESTAURANTES
INSERT INTO dbo.Restaurante (Nombre, Especialidad, HoraApertura, HoraCierre) VALUES 
('La Cantina Universitaria', 'Comida Casera', '08:00', '20:00'),
('Burger Campus', 'Hamburguesas', '11:00', '22:00'),
('Pizza Study', 'Italiana', '12:00', '23:00'),
('Green Garden', 'Ensaladas & Saludable', '09:00', '18:00'),
('Sushi Master Box', 'Asiática', '13:00', '22:00'), -- Corregido: era un email
('Taco Express', 'Mexicana', '10:00', '20:00'),
('Coffee Break', 'Cafetería', '07:00', '21:00'),
('Wok & Roll', 'Oriental', '12:00', '21:00'),
('El Rincon del Sabor', 'Platillos Locales', '11:00', '19:00'),
('Pasta & Co', 'Italiana', '12:00', '22:00');

-- 3. PLATILLOS (Necesarios para DetallePedido)
DECLARE @Res1 INT = (SELECT TOP 1 Id FROM dbo.Restaurante WHERE Nombre = 'La Cantina Universitaria');
DECLARE @Res2 INT = (SELECT TOP 1 Id FROM dbo.Restaurante WHERE Nombre = 'Burger Campus');
DECLARE @Res3 INT = (SELECT TOP 1 Id FROM dbo.Restaurante WHERE Nombre = 'Pizza Study');

INSERT INTO dbo.Platillo (IdRestaurante, Nombre, Precio) VALUES 
(@Res1, 'Menú del Día', 5.50),
(@Res1, 'Sopa de Pollo', 3.00),
(@Res2, 'Doble Cheese Burger', 8.50),
(@Res2, 'Papas Fritas XL', 2.50),
(@Res3, 'Pizza Pepperoni Mediana', 12.00),
(@Res3, 'Calzone Vegetariano', 9.00);

-- 4. PEDIDOS (Simulando transacciones reales)
DECLARE @User1 INT = (SELECT TOP 1 Id FROM dbo.Usuario WHERE Nombre = 'Juan Perez');
DECLARE @User2 INT = (SELECT TOP 1 Id FROM dbo.Usuario WHERE Nombre = 'Maria Garcia');

INSERT INTO dbo.Pedido (IdUsuario, FechaHora, CostoEnvio) VALUES 
(@User1, SYSDATETIME(), 1.50),
(@User2, SYSDATETIME(), 2.00);

-- 5. DETALLES DE PEDIDO
DECLARE @Ped1 INT = (SELECT TOP 1 IdPedido FROM dbo.Pedido WHERE IdUsuario = @User1 ORDER BY IdPedido DESC);
DECLARE @Ped2 INT = (SELECT TOP 1 IdPedido FROM dbo.Pedido WHERE IdUsuario = @User2 ORDER BY IdPedido DESC);

DECLARE @Plat1 INT = (SELECT TOP 1 Id FROM dbo.Platillo WHERE Nombre = 'Doble Cheese Burger');
DECLARE @Plat2 INT = (SELECT TOP 1 Id FROM dbo.Platillo WHERE Nombre = 'Papas Fritas XL');
DECLARE @Plat3 INT = (SELECT TOP 1 Id FROM dbo.Platillo WHERE Nombre = 'Menú del Día');

INSERT INTO dbo.DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES 
(@Ped1, @Plat1, 1, 8.50),
(@Ped1, @Plat2, 2, 5.00),
(@Ped2, @Plat3, 1, 5.50);

PRINT 'Datos dummy insertados correctamente.';
GO
