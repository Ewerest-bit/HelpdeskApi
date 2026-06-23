# Helpdesk API

REST API для системы обработки заявок (helpdesk). Позволяет регистрировать пользователей, создавать заявки (тикеты), назначать исполнителей, менять статусы и вести переписку в комментариях.

## Возможности

* Управление пользователями (клиенты и агенты поддержки)
* CRUD по заявкам с фильтрацией по статусу и приоритету
* Комментарии к заявкам (вложенный ресурс)
* Связи между сущностями с защитой целостности данных (внешние ключи)
* Покрытие бизнес-логики unit-тестами

## Стек

* C# / .NET 9
* ASP.NET Core (Web API)
* Entity Framework Core
* PostgreSQL
* xUnit (тесты)
* Swagger (документация API)

## Структура проекта

* `Controllers` — контроллеры, принимают HTTP-запросы
* `Services` — бизнес-логика
* `Models` — сущности (User, Ticket, Comment)
* `DTOs` — объекты передачи данных
* `Data` — DbContext и доступ к базе
* `Migrations` — миграции схемы базы данных
* `Helpdesk.Tests` — unit-тесты (xUnit, EF Core InMemory)

## Сущности

* **User** — пользователь (клиент или агент поддержки)
* **Ticket** — заявка: тема, описание, статус, приоритет, автор, исполнитель
* **Comment** — комментарий к заявке

## Эндпоинты

### Пользователи
* `GET /api/users` — список
* `GET /api/users/{id}` — по id
* `POST /api/users` — создать
* `DELETE /api/users/{id}` — удалить

### Заявки
* `GET /api/tickets` — список (фильтры: `?status=New&priority=High`)
* `GET /api/tickets/{id}` — по id
* `POST /api/tickets` — создать
* `PUT /api/tickets/{id}` — обновить (статус, исполнитель)
* `DELETE /api/tickets/{id}` — удалить

### Комментарии
* `GET /api/tickets/{ticketId}/comments` — комментарии заявки
* `POST /api/tickets/{ticketId}/comments` — добавить комментарий

## Запуск

1. Установить PostgreSQL.
2. В файле `appsettings.json` указать свой пароль в строке подключения (заменить `YOUR_PASSWORD`).
3. Применить миграции:
dotnet ef database update
4. Запустить проект:
dotnet run
5. Открыть Swagger: `https://localhost:<порт>/swagger`

## Тесты
dotnet test
