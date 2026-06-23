using EpicWorld.Domain.Entities;

namespace EpicWorld.Application.Features.Authentication;

/// <summary>Authentication result — mirrors the Angular `AuthResult`.</summary>
public class AuthResultDto
{
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
    public int ExpiresIn { get; set; }
    public AuthUserDto User { get; set; } = null!;
}

/// <summary>The signed-in admin — mirrors the Angular `User` (subset).</summary>
public class AuthUserDto
{
    public string Id { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = "";
    public string Email { get; set; } = null!;
    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
    public string Status { get; set; } = null!;

    public static AuthUserDto From(User user, IReadOnlyList<string> roleCodes)
    {
        var (first, last) = SplitName(user.Name);
        return new AuthUserDto
        {
            Id = user.PublicId.ToString(),
            FirstName = first,
            LastName = last,
            Email = user.Email,
            Roles = roleCodes,
            Status = user.Status.ToString().ToLowerInvariant(),
        };
    }

    private static (string First, string Last) SplitName(string name)
    {
        var i = name.IndexOf(' ');
        return i < 0 ? (name, "") : (name[..i], name[(i + 1)..]);
    }
}
