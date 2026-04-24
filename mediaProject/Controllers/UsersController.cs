using Microsoft.AspNetCore.Mvc;
using mediaProject.DTOs;
using mediaProject.Interfaces;

namespace mediaProject.Controllers;

/// <summary>
/// Контроллер для управления пользователями и авторизацией
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Регистрация нового пользователя
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
    {
        try
        {
            var user = await _userService.RegisterUserAsync(dto.Login, dto.Password, dto.FullName, dto.Email);
            return Ok(new { userId = user.Id, message = "Пользователь успешно зарегистрирован" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при регистрации пользователя");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Авторизация пользователя
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        try
        {
            var session = await _userService.AuthenticateAsync(dto.Login, dto.Password);
            if (session == null)
                return Unauthorized(new { error = "Неверный логин или пароль" });

            var response = new AuthResponseDto
            {
                Token = session.Token,
                UserId = session.UserId,
                UserName = session.User.FullName,
                Role = session.User.Role.ToString(),
                ExpiresAt = session.ExpiresAt
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при авторизации");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Выход из системы
    /// </summary>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromHeader(Name = "Authorization")] string token)
    {
        try
        {
            await _userService.LogoutAsync(token);
            return Ok(new { message = "Выход выполнен успешно" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при выходе");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение всех пользователей
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var users = await _userService.GetAllUsersAsync();
            var result = users.Select(u => new
            {
                u.Id,
                u.Login,
                u.FullName,
                u.Email,
                Role = u.Role.ToString(),
                u.IsActive
            });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка пользователей");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение пользователя по ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new { error = "Пользователь не найден" });

            return Ok(new
            {
                user.Id,
                user.Login,
                user.FullName,
                user.Email,
                Role = user.Role.ToString(),
                user.IsActive
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении пользователя");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Обновление логина/пароля сотрудника
    /// </summary>
    [HttpPut("{id}/credentials")]
    public async Task<IActionResult> UpdateEmployeeCredentials(int id, [FromBody] UpdateEmployeeCredentialsDto dto)
    {
        try
        {
            var requestingUserId = GetCurrentUserId();
            var success = await _userService.UpdateEmployeeCredentialsAsync(id, dto.Login, dto.Password, requestingUserId);

            if (!success)
                return Forbid();

            return Ok(new { message = "Данные сотрудника обновлены" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении данных сотрудника");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Удаление сотрудника
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        try
        {
            var requestingUserId = GetCurrentUserId();
            var success = await _userService.DeleteEmployeeAsync(id, requestingUserId);

            if (!success)
                return Forbid();

            return Ok(new { message = "Сотрудник удален" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении сотрудника");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Добавление сотрудника (только для руководителя)
    /// </summary>
    [HttpPost("employees")]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeDto dto)
    {
        try
        {
            var requestingUserId = GetCurrentUserId();
            var role = Enum.Parse<Enums.UserRole>(dto.Role, true);
            var user = await _userService.CreateEmployeeAsync(dto.Login, dto.Password, dto.FullName, role, requestingUserId, dto.Email);

            return Ok(new
            {
                user.Id,
                user.FullName,
                user.Email,
                Role = user.Role.ToString(),
                user.IsActive
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении сотрудника");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Назначение роли пользователю (только для Руководителя)
    /// </summary>
    [HttpPost("{id}/assign-role")]
    public async Task<IActionResult> AssignRole(int id, [FromBody] AssignRoleDto dto)
    {
        try
        {
            var requestingUserId = GetCurrentUserId();
            var role = Enum.Parse<Enums.UserRole>(dto.Role, true);
            var success = await _userService.AssignRoleAsync(dto.UserId, role, requestingUserId);
            
            if (!success)
                return Forbid();

            return Ok(new { message = "Роль успешно назначена" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при назначении роли");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Блокировка пользователя (для Технического администратора)
    /// </summary>
    [HttpPost("{id}/block")]
    public async Task<IActionResult> BlockUser(int id)
    {
        try
        {
            var requestingUserId = GetCurrentUserId();
            var success = await _userService.BlockUserAsync(id, requestingUserId);
            
            if (!success)
                return Forbid();

            return Ok(new { message = "Пользователь заблокирован" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при блокировке пользователя");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Разблокировка пользователя
    /// </summary>
    [HttpPost("{id}/unblock")]
    public async Task<IActionResult> UnblockUser(int id)
    {
        try
        {
            var requestingUserId = GetCurrentUserId();
            var success = await _userService.UnblockUserAsync(id, requestingUserId);
            
            if (!success)
                return Forbid();

            return Ok(new { message = "Пользователь разблокирован" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при разблокировке пользователя");
            return BadRequest(new { error = ex.Message });
        }
    }

    private int GetCurrentUserId()
    {
        if (HttpContext.Items.TryGetValue(Middleware.TokenSessionMiddleware.HttpContextUserIdKey, out var userIdObj)
            && userIdObj is int userId)
        {
            return userId;
        }

        throw new UnauthorizedAccessException("Необходима авторизация");
    }
}
