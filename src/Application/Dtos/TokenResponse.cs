namespace StarTechTask.Application.Dtos;

public record TokenResponse(string AccessToken, string TokenType, int ExpiresIn);
