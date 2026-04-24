namespace mediaProject.DTOs;

/// <summary>
/// DTO для регистрации пользователя
/// </summary>
public class RegisterUserDto
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

/// <summary>
/// DTO для авторизации
/// </summary>
public class LoginDto
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// DTO для ответа с токеном
/// </summary>
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

/// <summary>
/// DTO для назначения роли
/// </summary>
public class AssignRoleDto
{
    public int UserId { get; set; }
    public string Role { get; set; } = string.Empty;
}

/// <summary>
/// DTO для добавления сотрудника
/// </summary>
public class CreateEmployeeDto
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Email { get; set; }
}

public class UpdateEmployeeCredentialsDto
{
    public string? Login { get; set; }
    public string? Password { get; set; }
}
