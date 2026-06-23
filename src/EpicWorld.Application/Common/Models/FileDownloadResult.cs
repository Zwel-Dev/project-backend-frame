namespace EpicWorld.Application.Common.Models;

public sealed record FileDownloadResult
{
    public bool IsRedirect { get; init; }
    public string? RedirectUrl { get; init; }
    public byte[]? Content { get; init; }
    public string? ContentType { get; init; }
    public string? FileName { get; init; }
}
