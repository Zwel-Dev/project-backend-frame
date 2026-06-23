namespace EpicWorld.Domain.Models;

public class JwtAuth
{
    public string? Key { get; set; }
    public string? Issuer { get; set; }
    public int TokenLifeTime { get; set; }
}
