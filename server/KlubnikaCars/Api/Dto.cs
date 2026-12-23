namespace KlubnikaCars;

public record LessonDto(string Id, string Type, string Topic, string InstructorId, string StartsAt,
    int DurationMinutes, int Price, int Capacity, int SeatsAvailable,
    int? Classroom, string? CarBrand, string? Url)
{
    public static LessonDto From(Lesson lesson)
    {
        var data = lesson.Data;
        return new LessonDto(lesson.Id, data.Type, data.Topic, data.InstructorId, data.StartsAt,
            data.DurationMinutes, data.Price, data.Capacity, lesson.SeatsAvailable,
            data.Classroom, data.CarBrand, data.Url);
    }
}

public record PersonDto(string Id, string Name);
public record EnrollmentDto(string Id, string LessonId, string StudentId,
    DateTimeOffset CreatedAt, DateTimeOffset? CancelledAt)
{
    public static EnrollmentDto From(Enrollment entry) =>
        new(entry.Id, entry.LessonId, entry.StudentId, entry.CreatedAt, entry.CancelledAt);
}

public record ErrorDto(string Code, string Message, Dictionary<string, string>? Details = null);
