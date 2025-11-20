
namespace StarTechTask.Infrastructure.Security
{
    public class ClientSecretService
    {
        public string HashSecret(string secret)
            => BCrypt.Net.BCrypt.HashPassword(secret);

        public bool VerifySecret(string secret, string hash)
            => BCrypt.Net.BCrypt.Verify(secret, hash);
    }
}
