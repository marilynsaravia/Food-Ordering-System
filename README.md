# FoodOrderingSystem

Aplicación web MVC desarrollada con **.NET 10 (ASP.NET Core MVC)**, **Entity Framework Core** y **SQL Server** para gestionar un menú de comida, categorías, carrito de compra y pedidos.

## Stack tecnológico

- **Framework:** .NET 10 / ASP.NET Core MVC
- **ORM:** Entity Framework Core (SQL Server)
- **Base de datos:** SQL Server / LocalDB
- **Frontend:** Razor Views, Bootstrap 5 y CSS personalizado
- **Control de versiones:** Git / GitHub


## Funcionalidades implementadas

- **Menú y categorías:** visualización de productos disponibles organizados por categorías.
- **Historial de pedidos (`MyOrders`):** listado de pedidos del usuario con filtrado por estado y rango de fechas, ordenación por fecha o importe y limpieza rápida de filtros.
- **Seguimiento de pedidos (`TrackOrder`):** vista de detalle con progreso visual por estados (`Pending`, `Confirmed`, `Preparing`, `OutForDelivery`, `Delivered`) y vista de estado cancelado (`Cancelled`).
- **Cancelación de pedidos:** posibilidad de cancelar pedidos desde `MyOrders` mientras se encuentren en `Pending` o `Confirmed`.


## En desarrollo

- **Autorización basada en roles y panel de administración:** 
- Refinamientos adicionales de interfaz y experiencia de usuario.