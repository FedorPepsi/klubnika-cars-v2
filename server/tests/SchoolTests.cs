using KlubnikaCars;

namespace School.Tests;

public class SchoolTests
{
    private readonly SchoolService school = Demo.CreateSchool();
    private readonly LessonDraft draft = new("drive", "Парковка", "i-1", "2027-02-01T10:00",
        60, 0, 1, CarBrand: "BMW");

    [Fact]
    public void EmptyTopic()
    {
        var error = Assert.Throws<ValidationError>(() => school.Create(draft with { Topic = "  " }));
        Assert.Equal("topic", error.Field);
    }

    [Fact]
    public void InvalidNumbers()
    {
        Assert.Throws<ValidationError>(() => school.Create(draft with { Price = -1 }));
        Assert.Throws<ValidationError>(() => school.Create(draft with { DurationMinutes = 0 }));
        Assert.Throws<ValidationError>(() => school.Create(draft with { Capacity = 0 }));
        Assert.Equal(0, school.Create(draft).Data.Price);
    }

    [Fact]
    public void TypeSpecificFields()
    {
        Assert.Throws<ValidationError>(() => school.Create(draft with { Type = "online", Url = "ftp://test" }));
        Assert.Throws<ValidationError>(() => school.Create(draft with { Type = "theory", Classroom = 0 }));
        Assert.Throws<ValidationError>(() => school.Create(draft with { CarBrand = "" }));
        Assert.Throws<ValidationError>(() => school.Create(draft with { Type = "other" }));
    }

    [Fact]
    public void InstructorBoundary()
    {
        Assert.Throws<ValidationError>(() => new Instructor("i", "Алексей", 2));
        Assert.Equal(3, new Instructor("i", "Алексей", 3).Experience);
    }

    [Fact]
    public void LessonCopyPreservesTypeAndDoesNotMutateRepository()
    {
        Lesson copy = school.Create(draft);
        Assert.IsType<DriveLesson>(copy);
        Assert.Contains("BMW", copy.Describe());
        Assert.True(copy.Enroll());
        Assert.False(copy.Enroll());
        Assert.Equal(1, school.Get(copy.Id).SeatsAvailable);
    }

    [Theory]
    [InlineData("09:01")]
    [InlineData("10:00")]
    [InlineData("10:59")]
    public void SameInstructorOverlap(string time)
    {
        school.Create(draft);
        Assert.Throws<ConflictError>(() => school.Create(draft with { StartsAt = "2027-02-01T" + time }));
        Assert.Single(school.Find());
    }

    [Fact]
    public void AdjacentIntervalsAndDifferentInstructors()
    {
        school.Create(draft);
        school.Create(draft with { StartsAt = "2027-02-01T11:00" });
        school.Create(draft with { InstructorId = "i-2" });
        Assert.Equal(3, school.Find().Count);
    }

    [Fact]
    public void PatchChecksScheduleAndPreservesOriginalOnFailure()
    {
        school.Create(draft);
        var second = school.Create(draft with { StartsAt = "2027-02-01T12:00" });
        Assert.Throws<ConflictError>(() => school.Update(second.Id, _ => draft));
        Assert.Equal(second.Data, school.Get(second.Id).Data);
        var updated = school.Update(second.Id, old => old with { Topic = "Новая тема" });
        Assert.Equal(second.Data.StartsAt, updated.Data.StartsAt);
    }

    [Fact]
    public void DuplicateEvenWithFreeSeats()
    {
        var lesson = school.Create(draft with { Capacity = 2 });
        school.Enroll(lesson.Id, "s-1");
        Assert.Throws<ConflictError>(() => school.Enroll(lesson.Id, "s-1"));
        Assert.Equal(1, school.Get(lesson.Id).SeatsAvailable);
    }

    [Fact]
    public void LastSeatAndCancellation()
    {
        var lesson = school.Create(draft);
        var entry = school.Enroll(lesson.Id, "s-1");
        Assert.Throws<ConflictError>(() => school.Enroll(lesson.Id, "s-2"));
        Assert.Throws<ConflictError>(() => school.Delete(lesson.Id));
        Assert.Throws<ConflictError>(() => school.Update(lesson.Id, x => x));
        Assert.NotNull(school.Cancel(entry.Id).CancelledAt);
        Assert.Throws<ConflictError>(() => school.Cancel(entry.Id));
        Assert.Equal(1, school.Get(lesson.Id).SeatsAvailable);
        school.Delete(lesson.Id);
        Assert.Throws<NotFoundError>(() => school.Get(lesson.Id));
    }

    [Fact]
    public void TwoRequestsForOneSeat()
    {
        string id = school.Create(draft).Id;
        int conflicts = 0;
        Parallel.ForEach(new[] { "s-1", "s-2" }, student =>
        {
            try { school.Enroll(id, student); }
            catch (ConflictError) { Interlocked.Increment(ref conflicts); }
        });
        Assert.Equal(1, conflicts);
        Assert.Single(school.Enrollments());
        Assert.Equal(0, school.Get(id).SeatsAvailable);
    }

    [Fact]
    public void SearchAndOrder()
    {
        school.Create(draft with { StartsAt = "2027-02-01T13:00" });
        school.Create(draft);
        Assert.Equal(new[] { "l-2", "l-1" }, school.Find("  ПАРК ").Select(x => x.Id));
        Assert.Empty(school.Find("гараж"));
    }

    [Fact]
    public void StatusCodes()
    {
        Assert.Equal(400, Endpoints.ToError(new ValidationError("topic", "Пусто")).Status);
        Assert.Equal(404, Endpoints.ToError(new NotFoundError("Нет")).Status);
        Assert.Equal(409, Endpoints.ToError(new ConflictError("Занято")).Status);
        var internalError = Endpoints.ToError(new Exception("secret"));
        Assert.Equal(500, internalError.Status);
        Assert.DoesNotContain("secret", internalError.Body.Message);
    }

    [Fact]
    public void SubstituteRepository()
    {
        var fake = new FakeLessons();
        var instructors = new MemoryRepository<Instructor>();
        instructors.Save(new Instructor("i-1", "Анна", 5));
        var service = new SchoolService(fake, new MemoryRepository<Student>(), instructors,
            new MemoryRepository<Enrollment>(), new SchoolPolicy());
        service.Create(draft);
        Assert.Equal("Парковка", Assert.Single(service.Find()).Data.Topic);
        Assert.Throws<ConflictError>(() => service.Create(draft));
        Assert.Equal(1, fake.Writes);
    }

    private class FakeLessons : IRepository<Lesson>
    {
        private readonly List<Lesson> items = [];
        public int Writes { get; private set; }
        public IReadOnlyList<Lesson> All() => items;
        public Lesson Get(string id) => items.Single(x => x.Id == id);
        public void Remove(string id) => items.Remove(Get(id));
        public void Save(Lesson lesson)
        {
            Writes++;
            items.RemoveAll(x => x.Id == lesson.Id);
            items.Add(lesson);
        }
    }
}
