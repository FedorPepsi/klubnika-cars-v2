using System.Text.Json;

namespace KlubnikaCars;

public static class Demo
{
    public static SchoolService CreateSchool(int? demoLimit = null)
    {
        var students = new MemoryRepository<Student>();
        students.Save(new Student("s-1", "Иван Иванов"));
        students.Save(new Student("s-2", "Анна Смирнова"));
        students.Save(new Student("s-3", "Мария Сидорова"));

        var instructors = new MemoryRepository<Instructor>();
        instructors.Save(new Instructor("i-1", "Алексей Петров", 12));
        instructors.Save(new Instructor("i-2", "Елена Волкова", 7));
        instructors.Save(new Instructor("i-3", "Сергей Новиков", 3));

        return new SchoolService(new MemoryRepository<Lesson>(), students, instructors,
            new MemoryRepository<Enrollment>(), new SchoolPolicy(), demoLimit);
    }

    public static void Seed(SchoolService school, bool firstLab = false)
    {
        school.Create(new("theory", "Правила ПДД", "i-1", "2027-02-01T09:00", 90, 500, 20, Classroom: 122));
        school.Create(new("theory", "Дорожные знаки и разметка", "i-1", "2027-02-01T10:30", 90, 1500, 20, Classroom: 124));
        school.Create(new("drive", "Параллельная парковка", "i-2", "2027-02-01T12:00", 45, 1200, 1, CarBrand: "BMW"));
        school.Create(new("drive", "Заезд в гараж", "i-3", "2027-02-01T13:00", 45, 1000, 1, CarBrand: "Audi"));
        school.Create(new("online", "Повторение ПДД", "i-1", "2027-02-01T17:00", 90, 2000, 50, Url: "https://example.org/theory"));
        if (firstLab) return;

        school.Create(new("drive", "Разворот в три приёма", "i-2", "2027-02-02T09:00", 45, 800, 1, CarBrand: "Škoda"));
        school.Create(new("theory", "Проезд перекрёстков", "i-3", "2027-02-02T11:00", 60, 700, 12, Classroom: 103));
        school.Create(new("online", "Разбор экзаменационных билетов", "i-1", "2027-02-02T18:00", 60, 500, 15, Url: "https://example.org/exam"));
    }

    public static void ConsoleDemo(SchoolService school, string? exportPath)
    {
        var catalog = school.Find();
        foreach (Lesson lesson in catalog) Console.WriteLine(lesson);

        if (exportPath != null)
        {
            var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(
                    System.Text.Unicode.UnicodeRanges.BasicLatin, System.Text.Unicode.UnicodeRanges.Cyrillic)
            };
            File.WriteAllText(exportPath, JsonSerializer.Serialize(catalog.Select(LessonDto.From), options));
        }

        using var log = new StreamWriter("school.log", append: true);
        void TryOperation(Action action)
        {
            try { action(); }
            catch (SchoolError error)
            {
                string line = $"[{error.Code}] {error.Message}";
                Console.WriteLine(line);
                log.WriteLine(line);
            }
        }

        TryOperation(() => school.Create(catalog[0].Data with { Topic = " " }));
        TryOperation(() => school.Get("l-999"));
        var entry = school.Enroll("l-3", "s-1");
        Console.WriteLine($"Запись {entry.Id}. Осталось мест: {school.Get("l-3").SeatsAvailable}");
        TryOperation(() => school.Enroll("l-3", "s-2"));
        school.Cancel(entry.Id);
        Console.WriteLine($"После отмены мест: {school.Get("l-3").SeatsAvailable}");
    }
}
