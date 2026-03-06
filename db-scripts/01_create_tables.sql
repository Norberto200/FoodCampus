/*
==============================================================================
SISTEMA: FoodCampus - University Delivery
ARQUITECTO: Senior Software Architect
OBJETIVO: DDL para SQL Server - Clean Architecture Persistence Layer
==============================================================================
*/

USE [master];
GO

-- Crear base de datos si no existe (Opcional, comentar si ya existe)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'FoodCampusDB')
BEGIN
    CREATE DATABASE [FoodCampusDB];
END
GO

USE [FoodCampusDB];
GO

-- ===========================================================================
-- 1. TABLAS DE SOPORTE (Requeridas para Integridad Referencial)
-- ===========================================================================

IF OBJECT_ID('dbo.Usuario', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuario (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nombre NVARCHAR(100) NOT NULL,
        Email NVARCHAR(255) UNIQUE NOT NULL,
        FechaRegistro DATETIME2 DEFAULT SYSDATETIME()
    );
END

IF OBJECT_ID('dbo.Platillo', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Platillo (
        Id INT PRIMARY KEY IDENTITY(1,1),
        IdRestaurante INT NOT NULL,
        Nombre NVARCHAR(150) NOT NULL,
        Precio DECIMAL(18, 2) NOT NULL CHECK (Precio >= 0),
        Activo BIT DEFAULT 1
    );
END

-- ===========================================================================
-- 2. TABLAS PRINCIPALES DEL SISTEMA
-- ===========================================================================

-- Tabla: Restaurante
IF OBJECT_ID('dbo.Restaurante', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Restaurante (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nombre NVARCHAR(150) NOT NULL, -- Requisito: Obligatorio
        Especialidad NVARCHAR(100) NULL,
        HoraApertura TIME NOT NULL,
        HoraCierre TIME NOT NULL,
        FechaCreacion DATETIME2 DEFAULT SYSDATETIME(),
        
        -- Validación de consistencia horaria básica
        CONSTRAINT CHK_Restaurante_Horario CHECK (HoraCierre > HoraApertura)
    );
END

-- Tabla: Pedido
IF OBJECT_ID('dbo.Pedido', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Pedido (
        IdPedido INT PRIMARY KEY IDENTITY(1,1),
        IdUsuario INT NOT NULL,
        FechaHora DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        CostoEnvio DECIMAL(18, 2) NOT NULL DEFAULT 0.00,
        
        -- Restricciones
        CONSTRAINT FK_Pedido_Usuario FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuario(Id),
        CONSTRAINT CHK_Pedido_CostoEnvio CHECK (CostoEnvio >= 0) -- Requisito: No negativo
    );
    
    CREATE INDEX IX_Pedido_IdUsuario ON dbo.Pedido(IdUsuario);
END

-- Tabla: DetallePedido
IF OBJECT_ID('dbo.DetallePedido', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DetallePedido (
        IdDetalle INT PRIMARY KEY IDENTITY(1,1),
        IdPedido INT NOT NULL,
        IdPlatillo INT NOT NULL,
        Cantidad INT NOT NULL,
        Subtotal DECIMAL(18, 2) NOT NULL,
        
        -- Restricciones e Integridad
        CONSTRAINT FK_Detalle_Pedido FOREIGN KEY (IdPedido) REFERENCES dbo.Pedido(IdPedido) ON DELETE CASCADE,
        CONSTRAINT FK_Detalle_Platillo FOREIGN KEY (IdPlatillo) REFERENCES dbo.Platillo(Id),
        CONSTRAINT CHK_Detalle_Cantidad CHECK (Cantidad > 0), -- Requisito: Mayor a 0
        CONSTRAINT CHK_Detalle_Subtotal CHECK (Subtotal >= 0)
    );
    
    CREATE INDEX IX_DetallePedido_IdPedido ON dbo.DetallePedido(IdPedido);
END

-- Relación de soporte: Platillo -> Restaurante
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Platillo_Restaurante')
BEGIN
    ALTER TABLE dbo.Platillo 
    ADD CONSTRAINT FK_Platillo_Restaurante FOREIGN KEY (IdRestaurante) REFERENCES dbo.Restaurante(Id);
END

GO
