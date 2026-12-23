namespace KlubnikaCars;

public sealed class TheoryLesson : Lesson
{
    public int Classroom { get; }
    public override string Details => $"Теория, аудитория {Classroom}";

    internal TheoryLesson(string id, LessonDraft data) : base(id, data)
    {
        if (data.Classroom is null or <= 0)
            throw new ValidationError("classroom", "Укажите положительный номер аудитории.");
        Classroom = data.Classroom.Value;
    }
}

public sealed class DriveLesson : Lesson
{
    public string CarBrand { get; }
    public override string Details => $"Вождение, {CarBrand}";

    internal DriveLesson(string id, LessonDraft data) : base(id, data)
    {
        if (string.IsNullOrWhiteSpace(data.CarBrand))
            throw new ValidationError("carBrand", "Укажите марку автомобиля.");
        CarBrand = data.CarBrand.Trim();
    }
}

public sealed class OnlineLesson : Lesson
{
    public string Url { get; }
    public override string Details => $"Онлайн, {Url}";

    internal OnlineLesson(string id, LessonDraft data) : base(id, data)
    {
        if (!Uri.TryCreate(data.Url, UriKind.Absolute, out var url) ||
            url.Scheme != Uri.UriSchemeHttps || string.IsNullOrEmpty(url.Host))
            throw new ValidationError("url", "Укажите ссылку https:// на занятие.");
        Url = data.Url!.Trim();
    }
}

public static class LessonFactory
{
    public static Lesson Create(string id, LessonDraft data) => data.Type switch
    {
        "theory" => new TheoryLesson(id, data with { CarBrand = null, Url = null }),
        "drive" => new DriveLesson(id, data with { Classroom = null, Url = null, CarBrand = data.CarBrand?.Trim() }),
        "online" => new OnlineLesson(id, data with { Classroom = null, CarBrand = null, Url = data.Url?.Trim() }),
        _ => throw new ValidationError("type", "Выберите вид занятия.")
    };
}
