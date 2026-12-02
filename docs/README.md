# Project Documentation

This repository contains three main components:

## MyTaskApp
A cross‑platform [MAUI](https://learn.microsoft.com/en-us/dotnet/maui/) application written in C# that manages tasks. The app provides a UI for logging in, viewing, creating, editing, and deleting tasks, along with settings and user management.

* `MyTaskApp/` – Core C# code, XAML pages, styles, converters, models, services.
* Dockerized build output in `MyTaskApp/bin/Release/net10.0-android`.

---

## MyTask
Infrastructure и tooling для Angular-клиента прикладного компонента:

### Основные файлы инфраструктуры

| Файл | Описание | Расположение | Назначение |
| --- | --- | --- | --- |
| **Dockerfile** | Docker-образ клиента | `MyTask/Dockerfile` | Сборка Angular-приложения в контейнер для deployments |
| **Nginx configuration** | Конфиг reverse proxy | `MyTask/nginx.conf` | SSL, статика, маршрутизация API, Gzip, headers |
| **.dockerignore** | Исключения из образа | `.dockerignore` | .git, node_modules, dist, .vscode, IDE файлы |

### TypeScript конфигурация

* **tsconfig.app.json** — настройки приложения (paths, entry point `src/main.ts`, exclude tests)
* **tsconfig.spec.json** — настройки тестов (Jasmine/Vitest pattern)
* **tsconfig.base.json** — общие типы и компиляция для всех проектов

### Angular конфигурация

* **angular.json** — scaffolding, dev/prod сервера, e2e конфиги

### Структура папок проекта

```
MyTask/
├── src/                    # Исходный код TypeScript/Angular
│   ├── app/               # Основные компоненты, модули, routes
│   ├── assets/            # Статичные файлы (фавиконки, иконки)
│   └── environments/      # DEV / Production конфиги
├── public/                # Публичные статические ресурсы
├── dist/                  # Сборочный результат (production build)
├── .angular/              # Кэш Angular (не коммитить в git)
├── node_modules/          # Зависимости npm/yarn/pnpm
│   └── packages/
│       ├── ng/           # Core библиотеки Angular
│       ├── primeflex/    # Grid/flex utilities
│       ├── primeng/      # UI компоненты (Button, Table, Dialog)
│       └── apexcharts/   # Графики для отчетов
├── nginx.conf             # Nginx конфиг для reverse proxy

### Основные формы приложения

Form name                 | Description                                | Компонент / View модель
:-------------------------|:-------------------------------------------|:------------------------
**LoginForm**             | Авторизация (login + refresh tokens)      | `LoginComponent`
**TaskListForm**          | Список задач с фильтрами (status/type)    | `TaskListComponent`
**TaskDetailForm**        | Просмотр/редактирование задачи            | `TaskDetailComponent`
**StatusForm**            | CRUD статусов задач                        | `StatusComponent`
**TypeForm**              | CRUD типов задач (Personal, Dev, Work)    | `TypeComponent`
**ExecutorForm**          | Добавление исполнителей                   | `ExecutorComponent`
**TimeSpentForm**         | Ввод затраченного времени                 | `TimeSpentComponent`
**OrderTasksForm**        | Drag-and-drop сортировка задач            | `OrderTasksComponent`
**ReportView**            | Отчёты (заглушка)                         | `ReportComponent`

### Основные сервисы

Service name               | Description                                    | Используется в формах
:--------------------------|:------------------------------------------------|:------------------------
**AuthService**            | JWT/cookie авторизация, refresh токены         | Login, TaskDetailForm
**TaskService**            | CRUD задач с фильтрацией                       | TaskList, TaskDetail
**StatusService**          | Управление статусами задач                      | StatusForm
**TypeService**            | CRUD типов задач                               | TypeForm
**ExecutorService**        | Исполнители (добавление/список)                | ExecutorForm
**TimeSpentService**       | Отслеживание времени                           | TimeSpentForm
**OrderService**           | Массовое обновление порядка                    | OrderTasksForm
**ReportService**          | Заглушка для будущих отчётов                   | ReportView

### Сборка и публикация

```bash
# Сборка клиента (production build)
ng build --configuration production --base-href /

# Сборка в Docker-контейнер
docker build -t mytask-client .

# Публикация с reverse proxy через Nginx
docker run -d \
  -p 80:80 -p 443:443 \
  -v ./nginx.conf:/etc/nginx/conf.d/default.conf \
  mytask-client

```

### Environment файлы

* **src/environments/environment.ts** — Development (localhost API)
* **src/environments/environment.prod.ts** — Production (API endpoint, CORS rules)

---

## MyTaskAPI
ASP.NET Core Web API (.NET 10, C#) — the backend service for task management.

### Основные формы

| Форма | Назначение | Контроллер |
| --- | --- | --- |
| **AuthViewModel** | Вход/регистрация, смена пароля | `/api/Login`, `/api/ChangePass` |
| **AdminViewModel** | Администрирование (создание пользователей) | `/api/Admin` |
| **TaskListViewModel** | Отображение списка задач с фильтрами | `GET /api/Tasks` |
| **TaskDetailsViewModel** | Редактирование/просмотр отдельной задачи | `GET/PUT/DELETE /api/Tasks/{id}` |
| **StatusFormViewModel** | Управление статусами (CRUD) | `/api/TaskStatus` |
| **TypeFormViewModel** | Управление типами задач | `/api/TaskTypes` |
| **ExecutorFormViewModel** | Регистрация исполнителей | `/api/Executors` |
| **TimeSpentViewModel** | Отслеживание затраченного времени | `POST /api/TimeSpent` |
| **OrderFormViewModel** | Drag‑and‑drop сортировка задач | `POST /api/OrderTasks` |
| **ReportViewModel** | Отчёты (заглушка) | `/api/Reports` |

### Основные сервисы

* **ITasksService / TasksService** – BLL для задач: фильтрация, вычисление времени, soft delete, перемещение.
* **AuthService** – JWT и cookie аутентификация, создание пользователей.
* **RoleManagerRepository** – Работа с ролями (Admin, User).
* **DbInitializer** – Инициализация seed‑данных (статусы, типы, admin‑пользователь).
* **OpenApiGen** – Генерация Swagger/OpenAPI спецификации.

### Модели данных и хранение

* **Entities** – EF Core сущности: `User`, `Task`, `TaskStatus`, `TaskType`, `Executor`, `TimeSpent`.
* **ApplicationDbContext** – PostgreSQL контекст (миграции в `migrations/`).
* **DTOs** – Transfer объекты для безопасной передачи данных между API и фронтами.

### Ключевые возможности

* **Authentication**: ASP.NET Identity + JWT Bearer (основной) и cookie schemes; конфигурация через `JwtSettings` / `CookieSettings` в `appsettings.json`.
* **Tasks**: CRUD с архивацией, статусы, типы, исполнители, планирование времени (`TimeSpent`, `orderNumber`).
* **Seed data**: статусы (*To Do, In Progress, Blocked, Testing, Done*) и типы задач (*Personal, Dev, Work*) создаются при миграции; admin-роль и юзер из `appsettings.json`.
* **OpenAPI/Swagger UI**: включён в Development режиме (`/openapi/v1.json`).

### API Endpoints (prefix `api/`)

| Область | URL / Методы |
| --- | --- |
| Auth | `GET/POST /api/Login`, `POST /api/ChangePass`, `GET /api/Admin` |
| Tasks | `GET /api/Tasks`, `GET/PUT/DELETE /api/Tasks/{id}`, `POST /api/Tasks` |
| Task state | `POST /api/ChangeState?TaskId&StateId` |
| Statuses | `GET /api/TaskStatus`, `PUT /api/TaskStatus` |
| Types | `GET/POST /api/TaskTypes`, `DELETE /api/TaskTypes/{id}` |
| Executors | `GET/POST /api/Executors` |
| Time tracking | `POST /api/TimeSpent` |
| Ordering | `POST /api/OrderTasks` (массовое обновление `orderNumber`) |
| Reports | `/api/Reports` — заглушка, не реализовано yet |

   * `MyTaskAPI/Controllers/` — API endpoints (auth, tasks, statuses, types, executors, reports).
   * `MyTaskAPI/Services/` — business logic (`ITasksService` / `TasksService`).
   * `MyTaskAPI/Model/` — EF Core entities and DTOs, `ApplicationDbContext` (Identity).
   * `MyTaskAPI/migrations/` — EF Core migrations (PostgreSQL, applied automatically at startup).
   * `MyTaskAPI/Dockerfile` — container build for the backend image.

   Key features:

   * **Authentication**: ASP.NET Identity + JWT Bearer (primary) and cookie schemes; configured via `JwtSettings` and `CookieSettings` sections in `appsettings.json`.
   * **Tasks**: CRUD with soft delete (archive by default), statuses, task types, executors, planned/total time tracking (`TimeSpent`), and drag‑and‑drop ordering (`orderNumber`).
   * **Seed data**: statuses (*To Do, In Progress, Blocked, Testing, Done*) and task types (*Personal, Dev, Work*) are created on migration; admin role and default admin user can be initialized via `GET /api/Admin` while the database is empty.
   * **OpenAPI/Swagger UI**: enabled in the Development environment at `/openapi/v1.json`.

   API endpoints (prefix `api/`):

   | Area | Endpoints |
   | --- | --- |
   | Auth | `GET/POST /api/Login`, `POST /api/ChangePass`, `GET /api/Admin` |
   | Tasks | `GET /api/Tasks`, `GET/PUT/DELETE /api/Tasks/{id}`, `POST /api/Tasks` |
   | Task state | `POST /api/ChangeState?TaskId&StateId` |
   | Statuses | `GET /api/TaskStatus`, `PUT /api/TaskStatus` |
   | Types | `GET/POST /api/TaskTypes`, `DELETE /api/TaskTypes/{id}` |
   | Executors | `GET/POST /api/Executors` |
   | Time tracking | `POST /api/TimeSpent` |
   | Ordering | `POST /api/OrderTasks` (batch update of `orderNumber`) |
   | Reports | `api/Reports` — placeholder, endpoints not implemented yet |

Other notable files:

* `LICENSE` – MIT license.
* `.gitignore`, `.editorconfig`, `.vscode` settings.

## Getting Started

```bash
# Build the MAUI app
cd MyTaskApp
# (follow platform‑specific instructions)

# Run Docker container
cd MyTask
docker build -t mytask .
```

### Running the backend API locally

```bash
# 1. Start PostgreSQL
docker compose up db -d

# 2. Run the API (migrations are applied automatically at startup)
cd MyTaskAPI
dotnet run
```

* Swagger UI (Development environment only): `https://localhost:<port>/swagger` (spec at `/openapi/v1.json`).
* Connection string is read from the `DefaultConnection` key in `appsettings.json`.
* If the database is empty, call `GET /api/Admin` once to create the default roles and admin user (credentials from the `DefaultAdmin` section of `appsettings.json`).

For detailed build instructions, refer to the README files in each sub‑directory.
