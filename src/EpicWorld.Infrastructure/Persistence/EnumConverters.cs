using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EpicWorld.Infrastructure.Persistence;

/// <summary>
/// EF value converters that persist enums as their lower-cased name
/// (e.g. <c>AccountStatus.Pending → "pending"</c>) so stored values match the
/// Angular contract / schema reference. Tier stays PascalCase via the built-in
/// <c>HasConversion&lt;string&gt;()</c>.
/// </summary>
internal static class EnumConverters
{
    public static ValueConverter<T, string> Lower<T>() where T : struct, Enum =>
        new(v => v.ToString().ToLowerInvariant(), s => Enum.Parse<T>(s, true));
}
