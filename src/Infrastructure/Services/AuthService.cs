using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StarTechTask.Application.Configs;
using StarTechTask.Application.Dtos;
using StarTechTask.Application.Interfaces;
using StarTechTask.Infrastructure.Data;
using StarTechTask.Infrastructure.Security;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StarTechTask.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly JwtSettings _jwt;
        private readonly ClientSecretService _secretService;

        public AuthService(AppDbContext db, IOptions<JwtSettings> jwtOptions, ClientSecretService secretService)
        {
            _db = db;
            _jwt = jwtOptions.Value;
            _secretService = secretService;
        }

        public async Task<TokenResponse?> GetTokenAsync(TokenRequest request)
        {
            var client = await _db.ClientApps
                                  .FirstOrDefaultAsync(c => c.ClientId == request.ClientId && c.IsActive);
            if (client == null) return null;

            if (!_secretService.VerifySecret(request.ClientSecret, client.ClientSecretHash))
                return null;

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, client.ClientId),
                new Claim("client_db_id", client.Id.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwt.ExpireMinutes),
                signingCredentials: creds
            );

            return new TokenResponse(
                new JwtSecurityTokenHandler().WriteToken(token),
                "Bearer",
                _jwt.ExpireMinutes * 60
            );
        }
    }
}
