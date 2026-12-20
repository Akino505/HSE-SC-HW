
# КПО «ВышМаркет» - Домашнее задание №4

## Описание проекта

Проект представляет собой систему оформления и оплаты заказов на основе микросервисной архитектуры.

Система состоит из двух бизнес-микросервисов, API Gateway, PostgreSQL и RabbitMQ.

## Архитектура

- **Orders.Api** - создание заказов, получение списка заказов и просмотр статусов.
- **Payments.Api** - создание счетов, пополнение баланса, просмотр баланса и обработка платежей.
- **ApiGateway** - маршрутизация HTTP-запросов к микросервисам.
- **PostgreSQL** - хранение данных микросервисов.
- **RabbitMQ** - асинхронный обмен событиями.

Каждый микросервис использует собственную базу данных:
- `orders_db`
- `payments_db`

## Технологии

- C#
- ASP.NET Core
- Entity Framework Core
- PostgreSQL
- RabbitMQ
- Docker и Docker Compose
- YARP Reverse Proxy
- Swagger / OpenAPI

## Основные API

### Payments Service

- `POST /api/accounts` - создание счёта.
- `POST /api/accounts/deposit` - пополнение счёта.
- `GET /api/accounts/{userId}/balance` - получение баланса.

### Orders Service

- `POST /api/orders` - создание заказа.
- `GET /api/orders?userId={userId}` - список заказов пользователя.
- `GET /api/orders/{id}` - получение заказа по ID.

## Взаимодействие сервисов

1. Клиент отправляет запрос на создание заказа в Orders Service.
2. Заказ сохраняется со статусом `Pending`.
3. В одной транзакции с заказом сохраняется событие в Outbox.
4. Outbox Publisher отправляет событие `OrderCreatedEvent` в RabbitMQ.
5. Payments Service получает событие и проверяет его через Inbox.
6. В одной транзакции выполняется списание средств, сохраняется результат платежа и событие в Outbox.
7. Payments Service публикует `PaymentCompletedEvent`.
8. Orders Service получает результат и обновляет статус заказа на `Paid` или `Failed`.

## Надёжность и отказоустойчивость

- Используется Transactional Outbox для надёжной публикации событий.
- Используется Transactional Inbox для защиты от повторной обработки сообщений в Payments Service.
- Уникальный индекс по `MessageId` предотвращает повторную обработку одного события.
- Для операций с балансом используются транзакции PostgreSQL и блокировка строки `FOR UPDATE`.
- Сообщения RabbitMQ доставляются с ручным подтверждением (manual acknowledgement).
- Повторная доставка сообщений не должна приводить к повторному списанию средств.

## Запуск проекта

Требования:
- Docker Desktop
- Docker Compose

Из корневой папки проекта выполнить:

```bash
docker compose up --build
```

Остановка:

```bash
docker compose down
```

## Адреса сервисов

- API Gateway: `http://localhost:7258`
- Orders API Swagger: `http://localhost:7168/swagger`
- Payments API Swagger: `http://localhost:7266/swagger`
- RabbitMQ Management: `http://localhost:15672`

## Проверка работы

1. Создать счёт через Payments API.
2. Пополнить счёт.
3. Создать заказ через Orders API.
4. Проверить изменение статуса заказа.
5. Проверить уменьшение баланса пользователя.

## Базы данных

PostgreSQL содержит две отдельные базы данных:
- `orders_db`
- `payments_db`

Миграции Entity Framework Core применяются автоматически при запуске соответствующих сервисов.
