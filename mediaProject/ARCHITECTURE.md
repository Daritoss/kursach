# Архитектура системы управления медиацентром "Полимер"

## Обзор архитектуры

Система построена на основе **многоуровневой архитектуры** с четким разделением ответственности:

```
???????????????????????????????????????????????????????
?              Frontend (будущее)                     ?
?    React / Angular / Vue / Blazor                   ?
???????????????????????????????????????????????????????
                        ? HTTP/HTTPS
???????????????????????????????????????????????????????
?              API Layer (Controllers)                ?
?    UsersController, TasksController, etc.           ?
???????????????????????????????????????????????????????
                        ?
???????????????????????????????????????????????????????
?          Business Logic Layer (Services)            ?
?  UserService, TaskService, NotificationService      ?
???????????????????????????????????????????????????????
                        ?
???????????????????????????????????????????????????????
?         Data Access Layer (Repositories)            ?
?    Entity Framework Core + DbContext                ?
???????????????????????????????????????????????????????
                        ?
???????????????????????????????????????????????????????
?              Database Layer                         ?
?    PostgreSQL / SQL Server / MySQL                  ?
???????????????????????????????????????????????????????
```

## Компоненты системы

### 1. Models (Модели данных)
- **User** - Пользователи системы
- **Section** - Рубрики медиацентра
- **MediaTask** - Задачи
- **TaskAttachment** - Прикрепленные файлы
- **TaskComment** - Комментарии
- **Notification** - Уведомления
- **UserSession** - Сессии пользователей
- **SystemLog** - Логи системы
- **Report** - Отчеты

### 2. Enums (Перечисления)
- **UserRole** - Роли пользователей
- **TaskStatus** - Статусы задач
- **NotificationType** - Типы уведомлений

### 3. DTOs (Data Transfer Objects)
- **UserDtos** - DTO для работы с пользователями
- **TaskDtos** - DTO для работы с задачами
- **SectionDtos** - DTO для работы с рубриками
- **CommentDtos** - DTO для комментариев
- **NotificationDtos** - DTO для уведомлений
- **ReportDtos** - DTO для отчетов
- **AttachmentDtos** - DTO для файлов

### 4. Interfaces (Интерфейсы сервисов)
- **IUserService** - Управление пользователями
- **ITaskService** - Управление задачами
- **ISectionService** - Управление рубриками
- **IAttachmentService** - Работа с файлами
- **ICommentService** - Работа с комментариями
- **INotificationService** - Система уведомлений
- **IReportService** - Отчетность и аналитика
- **IAdminService** - Администрирование
- **IAuthorizationService** - Авторизация

### 5. Controllers (API контроллеры)
- **UsersController** - API для пользователей
- **TasksController** - API для задач
- **SectionsController** - API для рубрик
- **CommentsController** - API для комментариев
- **NotificationsController** - API для уведомлений
- **ReportsController** - API для отчетов

## Реализованные паттерны проектирования

### 1. Repository Pattern (будущее)
Изоляция логики доступа к данным от бизнес-логики.

### 2. Service Layer Pattern
Вся бизнес-логика инкапсулирована в сервисах.

### 3. Dependency Injection
ASP.NET Core DI для управления зависимостями.

### 4. DTO Pattern
Разделение моделей данных и объектов передачи данных.

### 5. Interface Segregation
Четкое разделение интерфейсов по функциональности.

## Безопасность

### Аутентификация и авторизация

#### Текущая реализация (заглушка):
```csharp
private int GetCurrentUserId()
{
    return 1; // Заглушка
}
```

#### Рекомендуемая реализация:

**1. JWT Authentication**
```csharp
// Установка NuGet пакетов:
// - Microsoft.AspNetCore.Authentication.JwtBearer
// - System.IdentityModel.Tokens.Jwt

// Program.cs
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

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("DirectorOnly", policy => 
        policy.RequireRole("Director"));
    options.AddPolicy("ProducerOrDirector", policy => 
        policy.RequireRole("Director", "SectionProducer"));
    options.AddPolicy("EditorOrDirector", policy => 
        policy.RequireRole("Director", "Editor"));
});
```

**2. Использование в контроллерах**
```csharp
[Authorize] // Требуется авторизация
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    [Authorize(Policy = "ProducerOrDirector")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        // ...
    }
}
```

**3. Хэширование паролей - BCrypt**
```csharp
// NuGet: BCrypt.Net-Next
using BCrypt.Net;

public class PasswordHasher
{
    public static string HashPassword(string password)
    {
        return BCrypt.HashPassword(password, BCrypt.GenerateSalt(12));
    }

    public static bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Verify(password, hash);
    }
}
```

### Защита от атак

#### 1. SQL Injection
Entity Framework Core автоматически использует параметризованные запросы.

#### 2. CORS (Cross-Origin Resource Sharing)
```csharp
// Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        builder => builder
            .WithOrigins("https://yourfrontend.com")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials());
});

app.UseCors("AllowFrontend");
```

#### 3. Rate Limiting
```csharp
// NuGet: AspNetCoreRateLimit
builder.Services.Configure<IpRateLimitOptions>(options =>
{
    options.GeneralRules = new List<RateLimitRule>
    {
        new RateLimitRule
        {
            Endpoint = "*",
            Limit = 100,
            Period = "1m"
        }
    };
});
```

## База данных

### Рекомендуемая схема (Entity Framework Core)

**1. DbContext**
```csharp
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
        // User
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Login)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasMany(u => u.AssignedTasks)
            .WithOne(t => t.Assignee)
            .HasForeignKey(t => t.AssigneeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Section
        modelBuilder.Entity<Section>()
            .HasOne(s => s.Producer)
            .WithOne(u => u.ManagedSection)
            .HasForeignKey<Section>(s => s.ProducerId)
            .OnDelete(DeleteBehavior.Restrict);

        // MediaTask
        modelBuilder.Entity<MediaTask>()
            .HasOne(t => t.Section)
            .WithMany(s => s.Tasks)
            .HasForeignKey(t => t.SectionId)
            .OnDelete(DeleteBehavior.Cascade);

        // TaskAttachment
        modelBuilder.Entity<TaskAttachment>()
            .HasOne(a => a.Task)
            .WithMany(t => t.Attachments)
            .HasForeignKey(a => a.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        // TaskComment
        modelBuilder.Entity<TaskComment>()
            .HasOne(c => c.Task)
            .WithMany(t => t.Comments)
            .HasForeignKey(c => c.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        // Notification
        modelBuilder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(modelBuilder);
    }
}
```

**2. Миграции**
```bash
# Добавление миграции
dotnet ef migrations add InitialCreate

# Применение миграции
dotnet ef database update
```

**3. Connection String (appsettings.json)**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=mediacenter;Username=postgres;Password=yourpassword"
  }
}
```

## Background Services

### 1. Проверка дедлайнов и отправка уведомлений
```csharp
public class DeadlineCheckService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DeadlineCheckService> _logger;

    public DeadlineCheckService(
        IServiceProvider serviceProvider,
        ILogger<DeadlineCheckService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
                var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                // Проверка задач с приближающимся дедлайном (24 часа)
                var approachingTasks = await taskService.GetTasksWithApproachingDeadlineAsync(24);
                foreach (var task in approachingTasks)
                {
                    await notificationService.NotifyDeadlineApproachingAsync(
                        task.AssigneeId, 
                        task.Id);
                }

                // Проверка просроченных задач
                var overdueTasks = await taskService.GetOverdueTasksAsync();
                foreach (var task in overdueTasks)
                {
                    await notificationService.NotifyTaskOverdueAsync(
                        task.AssigneeId, 
                        task.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при проверке дедлайнов");
            }

            // Проверка каждый час
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}

// Регистрация в Program.cs
builder.Services.AddHostedService<DeadlineCheckService>();
```

### 2. Очистка неактивных сессий
```csharp
public class SessionCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();
            var adminService = scope.ServiceProvider.GetRequiredService<IAdminService>();
            
            await adminService.CleanupInactiveSessionsAsync();
            
            // Очистка каждые 15 минут
            await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
        }
    }
}
```

## File Storage

### Рекомендуемая структура хранения файлов

```
/storage
  /tasks
    /task_1
      /v1_document.docx
      /v2_document.docx
    /task_2
      /image.jpg
      /video.mp4
```

### Пример сервиса работы с файлами

```csharp
public class FileStorageService
{
    private readonly string _storagePath;
    private readonly long _maxFileSize = 100 * 1024 * 1024; // 100 MB
    private readonly string[] _allowedExtensions = { ".docx", ".pdf", ".jpg", ".png", ".mp4", ".avi" };

    public async Task<string> SaveFileAsync(int taskId, IFormFile file)
    {
        // Валидация
        if (file.Length > _maxFileSize)
            throw new Exception("Файл слишком большой");

        var extension = Path.GetExtension(file.FileName).ToLower();
        if (!_allowedExtensions.Contains(extension))
            throw new Exception("Неподдерживаемый формат файла");

        // Путь для сохранения
        var taskFolder = Path.Combine(_storagePath, "tasks", $"task_{taskId}");
        Directory.CreateDirectory(taskFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(taskFolder, fileName);

        // Сохранение
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return filePath;
    }
}
```

## Логирование

### Serilog рекомендуется для структурированного логирования

```csharp
// NuGet: Serilog.AspNetCore, Serilog.Sinks.File, Serilog.Sinks.Console

// Program.cs
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/mediacenter-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();
```

## Тестирование

### Unit тесты (xUnit)

```csharp
public class TaskServiceTests
{
    [Fact]
    public async Task CreateTask_ShouldReturnTask()
    {
        // Arrange
        var mockRepo = new Mock<ITaskRepository>();
        var service = new TaskService(mockRepo.Object);

        // Act
        var result = await service.CreateTaskAsync(
            "Test Task", 
            "Description", 
            1, 
            DateTime.Now.AddDays(7), 
            1, 
            1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Task", result.Title);
    }
}
```

## Производительность

### 1. Кэширование
```csharp
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();

// Использование
public class TaskService
{
    private readonly IMemoryCache _cache;

    public async Task<MediaTask> GetTaskByIdAsync(int id)
    {
        return await _cache.GetOrCreateAsync($"task_{id}", async entry =>
        {
            entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
            return await _repository.GetByIdAsync(id);
        });
    }
}
```

### 2. Асинхронные операции
Все операции с БД и I/O должны быть асинхронными.

### 3. Пагинация
```csharp
public async Task<PagedResult<MediaTask>> GetTasksAsync(int page, int pageSize)
{
    var tasks = await _context.Tasks
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    var total = await _context.Tasks.CountAsync();

    return new PagedResult<MediaTask>
    {
        Items = tasks,
        TotalCount = total,
        Page = page,
        PageSize = pageSize
    };
}
```

## Документация API

### Swagger/OpenAPI

```csharp
// Program.cs
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MediaCenter API",
        Version = "v1",
        Description = "API для системы управления медиацентром Полимер"
    });

    // JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

## Мониторинг

### Application Insights (Azure)
```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### Health Checks
```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<MediaCenterDbContext>();

app.MapHealthChecks("/health");
```

## Развертывание

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["mediaProject/mediaProject.csproj", "mediaProject/"]
RUN dotnet restore "mediaProject/mediaProject.csproj"
COPY . .
WORKDIR "/src/mediaProject"
RUN dotnet build "mediaProject.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "mediaProject.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "mediaProject.dll"]
```

### Docker Compose
```yaml
version: '3.8'
services:
  api:
    build: .
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Host=db;Database=mediacenter;Username=postgres;Password=password
    depends_on:
      - db

  db:
    image: postgres:15
    environment:
      POSTGRES_DB: mediacenter
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: password
    volumes:
      - postgres_data:/var/lib/postgresql/data

volumes:
  postgres_data:
```

## Следующие шаги для завершения проекта

1. ? **Модели и интерфейсы** - Готово
2. ? **Контроллеры** - Готово
3. ? **Реализация сервисов** - Следующий шаг
4. ? **Настройка БД и EF Core**
5. ? **JWT Авторизация**
6. ? **Background Services**
7. ? **File Storage**
8. ? **Unit тесты**
9. ? **Frontend**
10. ? **Развертывание**
