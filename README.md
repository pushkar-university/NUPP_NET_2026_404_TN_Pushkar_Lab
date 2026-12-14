# Лабораторна робота №3 - LibraryManagement

Розширення інформаційної системи управління бібліотекою з використанням Entity Framework Core та реляційної бази даних SQLite.

## Реалізована функціональність

- Моделі реляційної бази даних.
- Конфігурація DbContext за допомогою Fluent API.
- Наслідування за підходом Table-per-Type.
- Зв'язки між сутностями бази даних.
- Шаблон проєктування Repository.
- Асинхронний CRUD-сервіс із доступом до бази даних.

## Вимоги

- .NET 8 SDK
- Entity Framework Core 8
- SQLite

## Запуск проєкту

```sh
dotnet restore
dotnet build
dotnet test
```

## Створення бази даних

```sh
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate --project LibraryManagement.Infrastructure --startup-project LibraryManagement.Console
dotnet ef database update --project LibraryManagement.Infrastructure --startup-project LibraryManagement.Console
```

## Запуск консольного застосунку

```sh
dotnet run --project LibraryManagement.Console
```
