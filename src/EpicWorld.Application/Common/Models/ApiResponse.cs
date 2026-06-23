namespace EpicWorld.Application.Common.Models;

/// <summary>
/// Standard response envelope — mirrors the Angular `ApiResponse<T>`
/// (`{ data, message?, success }`) so the admin app's `ApiService` unwraps
/// `res.data` unchanged when `USE_MOCK_*` is flipped off.
/// </summary>
public class ApiResponse<T>
{
    public T? Data { get; set; }
    public string? Message { get; set; }
    public bool Success { get; set; } = true;

    public ApiResponse() { }

    public ApiResponse(T? data, bool success = true, string? message = null)
    {
        Data = data;
        Success = success;
        Message = message;
    }
}

/// <summary>Factory helpers for the response envelope.</summary>
public static class ApiResponse
{
    public static ApiResponse<T> Ok<T>(T data, string? message = null) => new(data, true, message);

    public static ApiResponse<object?> Fail(string message) => new(null, false, message);
}

/// <summary>Paginated list envelope — mirrors the Angular `PaginatedResponse<T>`.</summary>
public class PaginatedResponse<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

    public PaginatedResponse() { }

    public PaginatedResponse(IReadOnlyList<T> items, int total, int page, int pageSize)
    {
        Items = items;
        Total = total;
        Page = page;
        PageSize = pageSize;
    }
}
