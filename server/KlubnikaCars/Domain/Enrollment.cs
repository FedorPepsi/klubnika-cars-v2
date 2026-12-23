namespace KlubnikaCars;

// Ссылки по id. После отмены запись остаётся в истории.
public record Enrollment(string Id, string LessonId, string StudentId,
    DateTimeOffset CreatedAt, DateTimeOffset? CancelledAt = null) : IIdentifiable
{
    public Enrollment Cancel(DateTimeOffset now)
    {
        if (CancelledAt != null) throw new ConflictError("Запись уже отменена.");
        return this with { CancelledAt = now };
    }
}
