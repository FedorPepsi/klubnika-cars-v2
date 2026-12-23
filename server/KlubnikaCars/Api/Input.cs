using System.Text.Json;

namespace KlubnikaCars;

// У PATCH пропущенные поля берём из старого занятия. Явный null не равен пропуску.
public class Input(JsonElement body)
{
    private void CheckFields(params string[] allowed)
    {
        if (body.ValueKind != JsonValueKind.Object)
            throw new ValidationError("body", "Ожидается объект JSON.");
        foreach (var field in body.EnumerateObject())
        {
            if (!allowed.Contains(field.Name))
                throw new ValidationError(field.Name, "Неизвестное поле.");
        }
    }

    private string Text(string name, string? previous = null)
    {
        if (!body.TryGetProperty(name, out var value)) return previous ?? "";
        if (value.ValueKind != JsonValueKind.String)
            throw new ValidationError(name, "Введите текст.");
        return value.GetString()!.Trim();
    }

    private int Number(string name, int? previous)
    {
        if (!body.TryGetProperty(name, out var value))
            return previous ?? throw new ValidationError(name, "Заполните поле.");
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out int number))
            throw new ValidationError(name, "Введите целое число.");
        return number;
    }

    public LessonDraft Lesson(LessonDraft? old = null)
    {
        CheckFields("type", "topic", "instructorId", "startsAt", "durationMinutes",
            "price", "capacity", "classroom", "carBrand", "url");
        if (!body.EnumerateObject().Any()) throw new ValidationError("body", "Передайте поля занятия.");
        var type = Text("type", old?.Type);
        return new LessonDraft(type, Text("topic", old?.Topic), Text("instructorId", old?.InstructorId),
            Text("startsAt", old?.StartsAt), Number("durationMinutes", old?.DurationMinutes),
            Number("price", old?.Price), Number("capacity", old?.Capacity),
            body.TryGetProperty("classroom", out _) ? Number("classroom", null) : old?.Classroom,
            Text("carBrand", old?.CarBrand),
            Text("url", old?.Url));
    }

    public (string LessonId, string StudentId) Enrollment()
    {
        CheckFields("lessonId", "studentId");
        return (Text("lessonId"), Text("studentId"));
    }
}
