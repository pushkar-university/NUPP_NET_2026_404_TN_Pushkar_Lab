# Лабораторна робота №4 - LibraryManagement

Розширення інформаційної системи управління бібліотекою з використанням ASP.NET Core Web API.

## Реалізована функціональність

- REST API для двох сутностей.
- Асинхронні CRUD-операції.
- Окремі моделі для REST API.
- Трирівнева архітектура застосунку.
- Впровадження залежностей (Dependency Injection).
- Пагінація результатів.
- Інтеграція з Entity Framework Core та SQLite.
- Документація API за допомогою Swagger.

## Вимоги

- .NET 8 SDK
- ASP.NET Core
- Entity Framework Core 8
- SQLite

## Запуск проєкту

```sh
dotnet restore
dotnet build
dotnet test
dotnet run --project LibraryManagement.REST
```

Для перевірки REST API використовується Swagger.
