# AnroveTeledoc

Тестовое задание для компании Teledoc.

Исполнитель: Вегеле Андрей

[![Email](https://img.shields.io/badge/Email-andrey%40vegele.ru-blue?style=flat&logo=gmail)](mailto:andrey@vegele.ru)
[![Telegram](https://img.shields.io/badge/Telegram-%40anrove-26A5E4?style=flat&logo=telegram)](https://t.me/anrove)

API-сервис для учета клиентов: юридических лиц, ИП и учредителей юридических лиц.

## Запуск

В корне проекта лежит `.env` с локальными настройками для `compose.yaml`.

```bash
docker compose up -d --build
```

После запуска:

- API: `http://localhost:15011`
- Swagger: `http://localhost:15011/swagger`
- PostgreSQL: `localhost:15432`
- Redis: `localhost:16379`
- RedisInsight: `http://localhost:15540`
- Seq: `http://localhost:15341`

Миграции PostgreSQL применяются отдельным контейнером `web-migrations` через `efbundle-postgres`.

## Что реализовано

- ASP.NET Core Web API с OpenAPI/Swagger.
- PostgreSQL в Docker и EF Core Code First.
- Клиенты: ИНН, наименование, тип, даты создания и обновления.
- Учредители: ИНН, ФИО, даты создания и обновления.
- Типы клиентов: `UL` и `IP`.
- Явная связь many-to-many через `ClientFounder`.
- CRUD для клиентов и учредителей.
- Добавление и удаление учредителя у клиента.
- Правило: учредители доступны только для `UL`; `IP` не может иметь учредителей.
- Валидация ИНН, наименования клиента и ФИО.
- Пагинация, поиск, фильтрация и сортировка списков.

## Архитектура

Проект разделен на слои:

- `Domain` - бизнес-модель, value objects, доменные ошибки.
- `Application` - сценарии, handlers, validators, repository/cache abstractions.
- `Contracts` - DTO для внешнего API.
- `Infrastructure.Postgres` - EF Core, конфигурации, миграции, repositories.
- `Infrastructure.Redis` - cache-aside через `ICache`.
- `Web` - HTTP API, Swagger, DI, middleware.

В коде используются `Result<T, Error>`/`UnitResult<Error>`, чтобы ожидаемые ошибки не превращались в исключения. Value objects маппятся в EF Core как owned-типы там, где по их полям выполняются запросы и сортировка.

## Application

Сценарии разделены на команды и запросы:

- `ICommand` и `ICommandHandler` - операции, которые меняют состояние.
- `IQuery` и `IQueryHandler` - чтение данных без побочных эффектов.
- `FluentValidation` проверяет входные команды и запросы до выполнения сценария.
- `Scrutor` регистрирует handlers в DI сканированием assembly, поэтому новые сценарии не нужно вручную добавлять в контейнер.

Контроллеры остаются тонкими: принимают HTTP-данные, вызывают один handler и возвращают `EndpointResult`.

## Настройки проекта

- `Directory.Packages.props` держит версии NuGet-пакетов в одном месте.
- `Directory.Build.props` задает общие правила сборки, nullable, analyzers, StyleCop и warnings-as-errors.
- `.editorconfig` фиксирует стиль кода и форматирование для IDE и анализаторов.

## Дополнительно

- Redis-кеш для точечных чтений клиента и учредителя.
- Seq и Serilog для логов.
- Unit-тесты для value objects и доменных правил.
- Интеграционные тесты основных API-сценариев через `WebApplicationFactory` и `Testcontainers`.
- В интеграционных тестах поднимаются реальные PostgreSQL и Redis.
- CI в GitHub Actions: restore, build, test и `docker compose build`.

## Примеры валидных ИНН

Юридические лица:

- `7707083893`
- `7830002293`
- `7704217370`
- `7701234560`
- `5406789120`

ИП:

- `500100732259`
- `772816897110`
- `616411521317`
- `590312345682`
- `780612345668`
