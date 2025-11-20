namespace StarTechTask.Application.Configs;

public class JwtSettings
{
    public string Key { get; set; } = null!;
    public string Issuer { get; set; } = "StarTech";
    public string Audience { get; set; } = "StarTechClients";
    public int ExpireMinutes { get; set; } = 60;
}
