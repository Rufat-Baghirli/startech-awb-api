using StarTechTask.Application.Dtos;

namespace StarTechTask.Application.Interfaces;

public interface IAuthService
{
    /// <summary>
    /// Validates client_id/client_secret and returns JWT token or null.
    /// </summary>
    Task<TokenResponse?> GetTokenAsync(TokenRequest request);
}
