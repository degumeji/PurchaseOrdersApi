# Purchase Orders API

API REST desarrollada en .NET 8 para la gestión de órdenes de compra.

## Tecnologías
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- AutoMapper
- Swagger
- Docker

## Requisitos
- .NET SDK 8
- SQLite (incluido por EF Core)

## Ejecutar proyecto
```bash
dotnet restore
dotnet ef database update
dotnet run

## SWAGGER
http://localhost:5102/swagger/index.html
