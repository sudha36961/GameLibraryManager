namespace GameLibraryManager.Exceptions;

public class AppException : Exception
{
    public AppException(string message) : base(message) { }
    public AppException(string message, Exception inner) : base(message, inner) { }
}

public class ValidationException : AppException
{
    public ValidationException(string message) : base(message) { }
}

public class EntityNotFoundException : AppException
{
    public EntityNotFoundException(string entity, Guid id)
        : base($"{entity} with id '{id}' was not found.") { }
}

public class DuplicateEntityException : AppException
{
    public DuplicateEntityException(string entity, string key)
        : base($"{entity} with key '{key}' already exists.") { }
}
