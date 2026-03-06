Actúa como un arquitecto de software senior especializado en .NET, Clean Architecture, SQL Server y Dapper.

Estoy desarrollando un proyecto universitario llamado "FoodCampus".

DESCRIPCIÓN:
FoodCampus es un sistema de delivery universitario desarrollado como aplicación de consola usando .NET 10 y C# 14.

El sistema debe:

• Gestionar un catálogo de restaurantes
• Registrar pedidos
• Registrar detalles de pedidos
• Consultar pedidos por usuario

REQUISITOS DE ARQUITECTURA:

El sistema debe seguir estrictamente Clean Architecture con las siguientes capas:

Domain
Application
Infrastructure
Console (API)

REGLAS DE DEPENDENCIA:

Domain → no depende de nadie
Application → depende solo de Domain
Infrastructure → depende de Application
Console → depende solo de Application

ESTRUCTURA DE PROYECTO:

/src
   FoodCampus.Domain
   FoodCampus.Application
   FoodCampus.Infrastructure
   FoodCampus.Console

BASE DE DATOS:

SQL Server

TABLAS:

Restaurante
Pedido
DetallePedido

RESTRICCIONES:

Cantidad > 0
CostoEnvio >= 0
Nombre de restaurante obligatorio

REQUISITOS DE C# 14:

• Uso de la palabra clave field en propiedades
• Uso de extension members
• Código limpio

PERSISTENCIA:

• Dapper
• Repositorios

INTERFAZ:

Aplicación de consola con menú interactivo.

IMPORTANTE:

Todo el código generado debe respetar Clean Architecture.

No se deben romper las dependencias entre capas.

Responde con código limpio, modular y profesional.