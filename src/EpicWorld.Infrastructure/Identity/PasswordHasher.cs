using EpicWorld.Application.Common.Interfaces.Identity;

namespace EpicWorld.Infrastructure.Identity;

/// <summary>BCrypt password hashing (replaces the old SMartLicense encoder).</summary>
public class PasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 11;

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false; // malformed/legacy hash → treat as a failed verify
        }
    }
}
