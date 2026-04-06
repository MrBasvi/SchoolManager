# SchoolManager API

Небольшой API: школы, классы, ученики.

Сделано на ASP.NET Core + SQLite.
Доступ к БД через ADO.NET, без EF/Dapper.

## Что внутри

- SchoolManager.Domain: модели и интерфейсы
- SchoolManager.Application: сервисы и DTO
- SchoolManager.Infrastructure: репозиторий SQLite, мапперы, инициализация БД
- SchoolManager.Presentation: контроллеры и запуск API

Поток простой: Controller -> Service -> Repository -> SQLite.

## Быстрый старт


База создается автоматически при старте.
SQL-скрипт лежит в SchoolManager.Presentation/schema.sql.

## Эндпоинты

Schools:
- GET /api/schools
- GET /api/schools/{id}
- POST /api/schools
- PUT /api/schools/{id}
- DELETE /api/schools/{id}

Classes:
- GET /api/classes
- GET /api/classes/{id}
- POST /api/classes
- PUT /api/classes/{id}
- DELETE /api/classes/{id}

Students:
- GET /api/students
- GET /api/students/{id}
- POST /api/students
- PUT /api/students/{id}
- DELETE /api/students/{id}

## Минимальные примеры

Создать школу:

```http
POST /api/schools
Content-Type: application/json

{
  "name": "School #1",
  "address": "Moscow, Lenina 10"
}
```

Создать класс:

```http
POST /api/classes
Content-Type: application/json

{
  "schoolId": 1,
  "name": "9A"
}
```

Создать ученика:

```http
POST /api/students
Content-Type: application/json

{
  "classId": 1,
  "firstName": "Ivan",
  "lastName": "Petrov",
  "birthDate": "2010-05-12"
}
```

## Коды ответов

- 200: успешно получили данные
- 201: успешно создали
- 204: успешно обновили/удалили
- 400: ошибка валидации
- 404: не найдено
