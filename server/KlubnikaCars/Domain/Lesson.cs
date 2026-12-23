using System.Globalization;

namespace KlubnikaCars;

// Значения до назначения идентификатора. Такую же запись можно передать из консоли.
public record LessonDraft(string Type, string Topic, string InstructorId, string StartsAt,
    int DurationMinutes, int Price, int Capacity, int? Classroom = null,
    string? CarBrand = null, string? Url = null);

public abstract class Lesson : IIdentifiable, IComparable<Lesson>
{
    public const string DateFormat = "yyyy-MM-dd'T'HH:mm";
    private int occupied;

    public string Id { get; }
    public LessonDraft Data { get; }
    public DateTime Start { get; }
    public DateTime End => Start.AddMinutes(Data.DurationMinutes);
    public int SeatsAvailable => Data.Capacity - occupied;
    public abstract string Details { get; }

    protected Lesson(string id, LessonDraft data)
    {
        if (string.IsNullOrWhiteSpace(data.Topic))
            throw new ValidationError("topic", "Укажите тему занятия.");
        if (string.IsNullOrWhiteSpace(data.InstructorId))
            throw new ValidationError("instructorId", "Выберите инструктора.");
        if (!DateTime.TryParseExact(data.StartsAt, DateFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime start))
            throw new ValidationError("startsAt", "Укажите дату и время.");
        if (data.DurationMinutes <= 0 || data.DurationMinutes > (DateTime.MaxValue - start).TotalMinutes)
            throw new ValidationError("durationMinutes", "Укажите допустимую длительность больше нуля.");
        if (data.Price < 0)
            throw new ValidationError("price", "Цена не может быть отрицательной.");
        if (data.Capacity < 1)
            throw new ValidationError("capacity", "Нужно хотя бы одно место.");

        Id = id;
        Data = data with { Topic = data.Topic.Trim() };
        Start = start;
    }

    // Данные неизменяемы, счётчик копируется по значению. Тип наследника сохраняется.
    public Lesson Copy() => (Lesson)MemberwiseClone();

    public bool Enroll()
    {
        if (SeatsAvailable == 0) return false;
        occupied++;
        return true;
    }

    public void CancelEnrollment()
    {
        if (occupied == 0) throw new ConflictError("Нет записи для отмены.");
        occupied--;
    }

    // Сначала время, затем уникальный идентификатор. Тот же порядок в браузере.
    public int CompareTo(Lesson? other)
    {
        if (other is null) return 1;
        int byTime = Start.CompareTo(other.Start);
        return byTime != 0 ? byTime : string.CompareOrdinal(Id, other.Id);
    }

    public static bool operator <(Lesson a, Lesson b) => a.CompareTo(b) < 0;
    public static bool operator >(Lesson a, Lesson b) => a.CompareTo(b) > 0;
    public virtual string Describe() =>
        $"{Id} | {Start:dd.MM.yyyy HH:mm} | {Data.Topic} | {Details} | " +
        $"{Data.DurationMinutes} мин | {Data.Price} руб. | свободно {SeatsAvailable} из {Data.Capacity}";

    public override string ToString() => Describe();
}
