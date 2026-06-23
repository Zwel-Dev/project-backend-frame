namespace EpicWorld.Application.Common.Models;

public sealed record UploadedFile(
    Stream Content,
    string FileName,
    long Length,
    string? ContentType);
