# Примеры использования API

## Авторизация и управление пользователями

### 1. Регистрация нового пользователя
```http
POST /api/users/register
Content-Type: application/json

{
  "login": "ivanov",
  "password": "SecurePassword123!",
  "fullName": "Иванов Иван Иванович",
  "email": "ivanov@spbstu.ru"
}
```

**Ответ:**
```json
{
  "userId": 1,
  "message": "Пользователь успешно зарегистрирован"
}
```

### 2. Авторизация
```http
POST /api/users/login
Content-Type: application/json

{
  "login": "ivanov",
  "password": "SecurePassword123!"
}
```

**Ответ:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": 1,
  "userName": "Иванов Иван Иванович",
  "role": "Director",
  "expiresAt": "2024-01-15T18:00:00Z"
}
```

### 3. Назначение роли (только для Руководителя)
```http
POST /api/users/1/assign-role
Authorization: Bearer {token}
Content-Type: application/json

{
  "userId": 2,
  "role": "SectionProducer"
}
```

### 4. Блокировка пользователя (для Технического администратора)
```http
POST /api/users/5/block
Authorization: Bearer {token}
```

## Управление рубриками

### 5. Создание рубрики
```http
POST /api/sections
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Новости кампуса",
  "description": "Актуальные новости и события СПбПУ",
  "producerId": 2
}
```

**Ответ:**
```json
{
  "id": 1,
  "name": "Новости кампуса",
  "description": "Актуальные новости и события СПбПУ",
  "producerId": 2,
  "producerName": "Петрова Мария Сергеевна",
  "createdAt": "2024-01-10T10:00:00Z",
  "totalTasks": 0,
  "completedTasks": 0,
  "inProgressTasks": 0
}
```

### 6. Получение прогресса по рубрике
```http
GET /api/sections/1/progress
Authorization: Bearer {token}
```

**Ответ:**
```json
{
  "New": 5,
  "InProgress": 12,
  "UnderReview": 3,
  "Accepted": 8,
  "Published": 25
}
```

## Управление задачами

### 7. Создание задачи
```http
POST /api/tasks
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Интервью с ректором",
  "description": "Провести интервью с ректором СПбПУ о планах развития университета. Подготовить вопросы заранее.",
  "assigneeId": 3,
  "deadline": "2024-01-20T18:00:00Z",
  "sectionId": 1
}
```

**Ответ:**
```json
{
  "id": 1,
  "title": "Интервью с ректором",
  "description": "Провести интервью с ректором СПбПУ о планах развития университета. Подготовить вопросы заранее.",
  "assigneeId": 3,
  "assigneeName": "Сидоров Петр Александрович",
  "createdAt": "2024-01-10T10:30:00Z",
  "deadline": "2024-01-20T18:00:00Z",
  "status": "New",
  "sectionId": 1,
  "sectionName": "Новости кампуса",
  "updatedAt": "2024-01-10T10:30:00Z",
  "attachmentsCount": 0,
  "commentsCount": 0
}
```

### 8. Получение задач с фильтрацией
```http
GET /api/tasks?sectionId=1&status=InProgress
Authorization: Bearer {token}
```

### 9. Изменение статуса задачи
```http
PATCH /api/tasks/1/status
Authorization: Bearer {token}
Content-Type: application/json

{
  "status": "InProgress"
}
```

### 10. Получение просроченных задач
```http
GET /api/tasks/overdue
Authorization: Bearer {token}
```

## Комментарии

### 11. Добавление комментария
```http
POST /api/tasks/1/comments
Authorization: Bearer {token}
Content-Type: application/json

{
  "text": "Отличная работа! Но нужно добавить цитаты из интервью.",
  "isRevisionRequest": false
}
```

### 12. Возврат задачи на доработку
```http
POST /api/tasks/1/comments/return-for-revision
Authorization: Bearer {token}
Content-Type: application/json

{
  "comment": "Необходимо переснять материал с лучшим освещением. Текущее качество недостаточно для публикации."
}
```

### 13. Получение комментариев задачи
```http
GET /api/tasks/1/comments
Authorization: Bearer {token}
```

**Ответ:**
```json
[
  {
    "id": 1,
    "taskId": 1,
    "authorId": 4,
    "authorName": "Козлова Елена Викторовна",
    "text": "Отличная работа! Но нужно добавить цитаты из интервью.",
    "createdAt": "2024-01-12T14:00:00Z",
    "isRevisionRequest": false
  },
  {
    "id": 2,
    "taskId": 1,
    "authorId": 4,
    "authorName": "Козлова Елена Викторовна",
    "text": "Необходимо переснять материал с лучшим освещением.",
    "createdAt": "2024-01-13T09:00:00Z",
    "isRevisionRequest": true
  }
]
```

## Уведомления

### 14. Получение непрочитанных уведомлений
```http
GET /api/notifications/unread
Authorization: Bearer {token}
```

**Ответ:**
```json
[
  {
    "id": 1,
    "type": "NewTaskAssigned",
    "title": "Новая задача",
    "message": "Вам назначена задача: Интервью с ректором",
    "taskId": 1,
    "createdAt": "2024-01-10T10:30:00Z",
    "isRead": false
  },
  {
    "id": 2,
    "type": "DeadlineApproaching",
    "title": "Приближается дедлайн",
    "message": "До дедлайна задачи 'Интервью с ректором' осталось менее 24 часов",
    "taskId": 1,
    "createdAt": "2024-01-19T18:00:00Z",
    "isRead": false
  }
]
```

### 15. Отметка уведомления как прочитанного
```http
POST /api/notifications/1/mark-read
Authorization: Bearer {token}
```

### 16. Отметка всех уведомлений как прочитанных
```http
POST /api/notifications/mark-all-read
Authorization: Bearer {token}
```

## Отчетность и аналитика

### 17. Создание отчета за период
```http
POST /api/reports
Authorization: Bearer {token}
Content-Type: application/json

{
  "startDate": "2024-01-01T00:00:00Z",
  "endDate": "2024-01-31T23:59:59Z",
  "sectionId": 1
}
```

**Ответ:**
```json
{
  "id": 1,
  "title": "Отчет за январь 2024",
  "startDate": "2024-01-01T00:00:00Z",
  "endDate": "2024-01-31T23:59:59Z",
  "sectionId": 1,
  "sectionName": "Новости кампуса",
  "tasksCreated": 45,
  "tasksCompleted": 38,
  "tasksOnTime": 35,
  "tasksOverdue": 3,
  "createdAt": "2024-02-01T10:00:00Z",
  "createdByName": "Иванов Иван Иванович"
}
```

### 18. Получение статистики по задачам
```http
GET /api/reports/statistics?startDate=2024-01-01&endDate=2024-01-31&sectionId=1
Authorization: Bearer {token}
```

**Ответ:**
```json
{
  "totalTasksCreated": 45,
  "totalTasksCompleted": 38,
  "tasksOnTime": 35,
  "tasksOverdue": 3,
  "averageCompletionTime": 4.5,
  "tasksByStatus": {
    "New": 5,
    "InProgress": 12,
    "UnderReview": 3,
    "Accepted": 8,
    "Published": 30
  }
}
```

### 19. Дашборд для куратора СПбПУ
```http
GET /api/reports/curator-dashboard
Authorization: Bearer {token}
```

**Ответ:**
```json
{
  "totalPublications": 250,
  "publicationsThisMonth": 38,
  "activeTasks": 20,
  "planCompletionPercentage": 95.0,
  "publicationsBySections": {
    "Новости кампуса": 150,
    "Студенческая жизнь": 60,
    "Наука и исследования": 40
  }
}
```

### 20. Метрики для руководителя
```http
GET /api/reports/director-metrics?startDate=2024-01-01&endDate=2024-01-31
Authorization: Bearer {token}
```

**Ответ:**
```json
{
  "taskStatistics": {
    "totalTasksCreated": 120,
    "totalTasksCompleted": 95,
    "tasksOnTime": 88,
    "tasksOverdue": 7,
    "averageCompletionTime": 5.2,
    "tasksByStatus": {
      "New": 15,
      "InProgress": 30,
      "UnderReview": 8,
      "Accepted": 12,
      "Published": 95
    }
  },
  "topPerformers": [
    {
      "userId": 3,
      "userName": "Сидоров Петр Александрович",
      "tasksCompleted": 25,
      "tasksInProgress": 5,
      "commentsAdded": 48,
      "filesUploaded": 35
    },
    {
      "userId": 5,
      "userName": "Смирнова Анна Дмитриевна",
      "tasksCompleted": 22,
      "tasksInProgress": 3,
      "commentsAdded": 52,
      "filesUploaded": 41
    }
  ],
  "statisticsBySections": {
    "Новости кампуса": {
      "totalTasksCreated": 45,
      "totalTasksCompleted": 38
    },
    "Студенческая жизнь": {
      "totalTasksCreated": 35,
      "totalTasksCompleted": 28
    },
    "Наука и исследования": {
      "totalTasksCreated": 40,
      "totalTasksCompleted": 29
    }
  },
  "totalUsers": 25,
  "activeUsers": 22
}
```

### 21. Активность сотрудников
```http
GET /api/reports/user-activity?startDate=2024-01-01&endDate=2024-01-31
Authorization: Bearer {token}
```

**Ответ:**
```json
[
  {
    "userId": 3,
    "userName": "Сидоров Петр Александрович",
    "tasksCompleted": 25,
    "tasksInProgress": 5,
    "commentsAdded": 48,
    "filesUploaded": 35
  },
  {
    "userId": 5,
    "userName": "Смирнова Анна Дмитриевна",
    "tasksCompleted": 22,
    "tasksInProgress": 3,
    "commentsAdded": 52,
    "filesUploaded": 41
  },
  {
    "userId": 7,
    "userName": "Волков Сергей Игоревич",
    "tasksCompleted": 20,
    "tasksInProgress": 4,
    "commentsAdded": 38,
    "filesUploaded": 28
  }
]
```

### 22. Экспорт отчета
```http
GET /api/reports/1/export?format=pdf
Authorization: Bearer {token}
```

## Типичные сценарии использования

### Сценарий 1: Создание и выполнение задачи

1. **Продюсер создает задачу для журналиста**
```http
POST /api/tasks
{
  "title": "Статья о научной конференции",
  "description": "Написать статью о прошедшей научной конференции",
  "assigneeId": 3,
  "deadline": "2024-01-25T18:00:00Z",
  "sectionId": 1
}
```

2. **Журналист получает уведомление и переводит задачу в работу**
```http
PATCH /api/tasks/5/status
{
  "status": "InProgress"
}
```

3. **Журналист прикрепляет файл с черновиком**
```http
POST /api/tasks/5/attachments
{
  "file": <файл>
}
```

4. **Журналист сдает на проверку**
```http
PATCH /api/tasks/5/status
{
  "status": "UnderReview"
}
```

5. **Редактор проверяет и оставляет комментарий**
```http
POST /api/tasks/5/comments
{
  "text": "Хорошая работа, но нужно добавить статистику",
  "isRevisionRequest": true
}
```

6. **Редактор возвращает на доработку**
```http
POST /api/tasks/5/comments/return-for-revision
{
  "comment": "Добавьте статистику участников конференции"
}
```

7. **После доработки журналист снова сдает**
```http
PATCH /api/tasks/5/status
{
  "status": "UnderReview"
}
```

8. **Редактор принимает работу**
```http
PATCH /api/tasks/5/status
{
  "status": "Accepted"
}
```

9. **После публикации статус меняется**
```http
PATCH /api/tasks/5/status
{
  "status": "Published"
}
```

### Сценарий 2: Руководитель просматривает отчеты

1. **Получение метрик за месяц**
```http
GET /api/reports/director-metrics?startDate=2024-01-01&endDate=2024-01-31
```

2. **Создание отчета для архива**
```http
POST /api/reports
{
  "startDate": "2024-01-01T00:00:00Z",
  "endDate": "2024-01-31T23:59:59Z"
}
```

3. **Экспорт отчета в PDF**
```http
GET /api/reports/1/export?format=pdf
```

### Сценарий 3: Куратор от СПбПУ проверяет прогресс

1. **Просмотр дашборда**
```http
GET /api/reports/curator-dashboard
```

2. **Просмотр отчетов по всем рубрикам**
```http
GET /api/reports
```

## Коды ответов

- **200 OK** - Успешный запрос
- **201 Created** - Ресурс успешно создан
- **400 Bad Request** - Ошибка в запросе
- **401 Unauthorized** - Требуется авторизация
- **403 Forbidden** - Недостаточно прав
- **404 Not Found** - Ресурс не найден
- **500 Internal Server Error** - Внутренняя ошибка сервера

## Заголовки

Все запросы (кроме регистрации и авторизации) должны содержать:
```
Authorization: Bearer {token}
Content-Type: application/json
```
