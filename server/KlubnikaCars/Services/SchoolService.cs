namespace KlubnikaCars;

public class SchoolService(
    IRepository<Lesson> lessons,
    IRepository<Student> students,
    IRepository<Instructor> instructors,
    IRepository<Enrollment> enrollments,
    ISchoolPolicy policy, int? demoLimit = null)
{
    private readonly object gate = new();
    private int lessonNumber;
    private int enrollmentNumber;

    // Справочники заполняются один раз при запуске.
    public IReadOnlyList<Student> Students => students.All();
    public IReadOnlyList<Instructor> Instructors => instructors.All();

    public IReadOnlyList<Lesson> Find(string query = "")
    {
        lock (gate)
        {
            return lessons.All()
                .Where(x => x.Data.Topic.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x)
                .Select(x => x.Copy()).ToList();
        }
    }

    public Lesson Get(string id)
    {
        lock (gate) return lessons.Get(id).Copy();
    }

    private Lesson Save(string id, LessonDraft draft)
    {
        Lesson lesson = LessonFactory.Create(id, draft);
        instructors.Get(draft.InstructorId);
        policy.CheckSchedule(lesson, lessons.All());
        lessons.Save(lesson);
        return lesson.Copy();
    }

    public Lesson Create(LessonDraft draft)
    {
        lock (gate)
        {
            if (lessonNumber >= demoLimit)
                throw new ConflictError("Достигнут лимит занятий в демонстрационной версии.");
            Lesson lesson = Save($"l-{lessonNumber + 1}", draft);
            lessonNumber++;
            return lesson;
        }
    }

    private Lesson Editable(string id)
    {
        Lesson lesson = lessons.Get(id);
        if (lesson.SeatsAvailable != lesson.Data.Capacity)
            throw new ConflictError("Сначала отмените активные записи на занятие.");
        return lesson;
    }

    public Lesson Update(string id, Func<LessonDraft, LessonDraft> change)
    {
        lock (gate)
        {
            LessonDraft previous = Editable(id).Data;
            return Save(id, change(previous));
        }
    }

    public void Delete(string id)
    {
        lock (gate)
        {
            Editable(id);
            lessons.Remove(id);
        }
    }

    public IReadOnlyList<Enrollment> Enrollments()
    {
        lock (gate) return enrollments.All();
    }

    public Enrollment GetEnrollment(string id)
    {
        lock (gate) return enrollments.Get(id);
    }

    public Enrollment Enroll(string lessonId, string studentId)
    {
        lock (gate)
        {
            if (string.IsNullOrWhiteSpace(lessonId))
                throw new ValidationError("lessonId", "Выберите занятие.");
            if (string.IsNullOrWhiteSpace(studentId))
                throw new ValidationError("studentId", "Выберите ученика.");

            Lesson lesson = lessons.Get(lessonId);
            students.Get(studentId);
            policy.CheckEnrollment(lesson, studentId, enrollments.All());
            if (enrollmentNumber >= demoLimit)
                throw new ConflictError("Достигнут лимит записей в демонстрационной версии.");
            if (!lesson.Enroll()) throw new ConflictError("Свободных мест нет.");

            var entry = new Enrollment($"e-{++enrollmentNumber}", lessonId, studentId, DateTimeOffset.UtcNow);
            enrollments.Save(entry);
            return entry;
        }
    }

    public Enrollment Cancel(string id)
    {
        lock (gate)
        {
            Enrollment cancelled = enrollments.Get(id).Cancel(DateTimeOffset.UtcNow);
            lessons.Get(cancelled.LessonId).CancelEnrollment();
            enrollments.Save(cancelled);
            return cancelled;
        }
    }
}
