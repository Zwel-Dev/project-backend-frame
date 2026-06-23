namespace EpicWorld.Application.Common.Exceptions;

/// <summary>Requested entity does not exist → maps to HTTP 404.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string entity, object key)
        : base($"{entity} '{key}' was not found.") { }
}

/// <summary>Authenticated but not permitted → maps to HTTP 403.</summary>
public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException(string message = "You do not have permission to perform this action.")
        : base(message) { }
}

/// <summary>A handled business-rule violation → maps to HTTP 400.</summary>
public class AppRuleException : Exception
{
    public AppRuleException(string message) : base(message) { }
}
