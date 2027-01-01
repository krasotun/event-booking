# EventBooking

Учебный проект.

REST API для управления мероприятиями и бронирования мест.

## Стек технологий

- C# / .NET 10
- ASP.NET Core Web API
- OpenAPI / Swagger UI
- In-Memory Storage (ConcurrentDictionary)

## Архитектура

- Domain — доменные модели и бизнес-правила.
- Application — сервисы и интерфейсы.
- Infrastructure — реализация репозиториев.
- Presentation — контроллеры и DTO.

## Запуск

`dotnet run --project EventBooking`

Документация API доступна по адресу http://localhost:5251/swagger# event-booking
