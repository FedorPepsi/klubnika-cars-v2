namespace KlubnikaCars;

public abstract class SchoolError(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

public class ValidationError(string field, string message) : SchoolError("VALIDATION", message)
{
    public string Field { get; } = field;
}

public class NotFoundError(string message) : SchoolError("NOT_FOUND", message);
public class ConflictError(string message) : SchoolError("CONFLICT", message);
