namespace Application.DTOs;

public record LoginDto(string Username, string Password);

public record RegisterDto(string Username, string Password, string Email);

public record AuthResponseDto(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public record RefreshTokenDto(string RefreshToken);
