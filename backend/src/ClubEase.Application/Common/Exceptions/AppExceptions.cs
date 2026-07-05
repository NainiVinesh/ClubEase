namespace ClubEase.Application.Common.Exceptions;

/// <summary>Base type for domain/application errors that map to specific HTTP status codes.</summary>
public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }
}

/// <summary>Requested resource does not exist (404).</summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message) { }
    public NotFoundException(string entity, object key) : base($"{entity} '{key}' was not found.") { }
}

/// <summary>Request violates a business rule or uniqueness constraint (409).</summary>
public class ConflictException : AppException
{
    public ConflictException(string message) : base(message) { }
}

/// <summary>Input failed validation (400).</summary>
public class ValidationException : AppException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }
}

/// <summary>Authenticated user lacks permission for the action (403).</summary>
public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "You are not allowed to perform this action.") : base(message) { }
}

/// <summary>Authentication failed or is required (401).</summary>
public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Authentication failed.") : base(message) { }
}
