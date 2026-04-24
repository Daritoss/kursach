# Быстрый старт

## Что уже реализовано

? **Модели данных** (9 моделей):
- User, Section, MediaTask, TaskAttachment, TaskComment
- Notification, UserSession, SystemLog, Report

? **Перечисления** (3 enum):
- UserRole (9 ролей), TaskStatus (5 статусов), NotificationType (6 типов)

? **Интерфейсы сервисов** (9 интерфейсов):
- IUserService, ITaskService, ISectionService
- IAttachmentService, ICommentService, INotificationService
- IReportService, IAdminService, IAuthorizationService

? **DTO (Data Transfer Objects)** (7 файлов):
- UserDtos, TaskDtos, SectionDtos, CommentDtos
- NotificationDtos, ReportDtos, AttachmentDtos

? **API Контроллеры** (6 контроллеров):
- UsersController, TasksController, SectionsController
- CommentsController, NotificationsController, ReportsController

? **Документация**:
- README.md - Общее описание проекта
- API_EXAMPLES.md - Примеры использования API
- ARCHITECTURE.md - Архитектура и рекомендации

## Что нужно реализовать дальше

### 1. Установка необходимых NuGet пакетов

```bash
# Entity Framework Core (для работы с БД)
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL

# JWT Authentication
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package System.IdentityModel.Tokens.Jwt

# BCrypt для хэширования паролей
dotnet add package BCrypt.Net-Next

# Swagger для документации API
dotnet add package Swashbuckle.AspNetCore

# Serilog для логирования
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.Console
dotnet add package Serilog.Sinks.File
```

### 2. Создание DbContext

Создайте файл `Data/MediaCenterDbContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using mediaProject.Models;

namespace mediaProject.Data;

public class MediaCenterDbContext : DbContext
{
    public MediaCenterDbContext(DbContextOptions<MediaCenterDbContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Section> Sections { get; set; }
    public DbSet<MediaTask> Tasks { get; set; }
    public DbSet<TaskAttachment> Attachments { get; set; }
    public DbSet<TaskComment> Comments { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<UserSession> UserSessions { get; set; }
    public DbSet<SystemLog> SystemLogs { get; set; }
    public DbSet<Report> Reports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // См. полный код в ARCHITECTURE.md
    }
}
```

### 3. Настройка appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=mediacenter;Username=postgres;Password=yourpassword"
  },
  "Jwt": {
    "Key": "your-secret-key-min-32-characters-long",
    "Issuer": "MediaCenterAPI",
    "Audience": "MediaCenterClient",
    "ExpireMinutes": 30
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### 4. Обновление Program.cs

```csharp
using Microsoft.EntityFrameworkCore;
using mediaProject.Data;
using mediaProject.Interfaces;
using mediaProject.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Добавление DbContext
builder.Services.AddDbContext<MediaCenterDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Добавление сервисов
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ISectionService, SectionService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IAuthorizationService, AuthorizationService>();

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

### 5. Создание миграций и БД

```bash
# Установка инструментов EF Core (если еще не установлены)
dotnet tool install --global dotnet-ef

# Создание первой миграции
dotnet ef migrations add InitialCreate

# Применение миграции к БД
dotnet ef database update
```

### 6. Реализация сервисов

Создайте папку `Services` и реализуйте классы для каждого интерфейса:

```csharp
// Services/UserService.cs
public class UserService : IUserService
{
    private readonly MediaCenterDbContext _context;
    
    public UserService(MediaCenterDbContext context)
    {
        _context = context;
    }
    
    // Реализация методов интерфейса
}
```

### 7. Запуск приложения

```bash
# Запуск приложения
dotnet run

# Swagger UI будет доступен по адресу:
# https://localhost:5001/swagger
```

## Тестирование API

После запуска можете протестировать API через:

1. **Swagger UI** - `https://localhost:5001/swagger`
2. **Postman** - импортируйте примеры из `API_EXAMPLES.md`
3. **curl** - примеры команд в `API_EXAMPLES.md`

## Структура проекта

```
mediaProject/
??? Controllers/          # API контроллеры
??? Models/              # Модели данных
??? Enums/               # Перечисления
??? DTOs/                # Data Transfer Objects
??? Interfaces/          # Интерфейсы сервисов
??? Services/            # Реализация сервисов (создать)
??? Data/                # DbContext (создать)
??? Program.cs           # Точка входа
??? README.md            # Описание проекта
??? API_EXAMPLES.md      # Примеры API
??? ARCHITECTURE.md      # Архитектура
```

## Полезные команды

```bash
# Сборка проекта
dotnet build

# Запуск приложения
dotnet run

# Запуск в режиме разработки с автоперезагрузкой
dotnet watch run

# Создание новой миграции
dotnet ef migrations add MigrationName

# Применение миграций
dotnet ef database update

# Откат миграции
dotnet ef database update PreviousMigrationName

# Удаление последней миграции
dotnet ef migrations remove
```

## Следующие шаги

1. ? Установите необходимые NuGet пакеты
2. ? Создайте DbContext
3. ? Настройте appsettings.json
4. ? Обновите Program.cs
5. ? Создайте и примените миграции
6. ? Реализуйте сервисы
7. ? Протестируйте API

## Дополнительные ресурсы

- [Entity Framework Core Documentation](https://docs.microsoft.com/ef/core/)
- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core/)
- [JWT Authentication](https://jwt.io/)
- [Swagger/OpenAPI](https://swagger.io/)

## Поддержка

При возникновении вопросов обращайтесь к:
- `README.md` - общая информация
- `API_EXAMPLES.md` - примеры использования
- `ARCHITECTURE.md` - детальная архитектура

Удачи в разработке! ??
