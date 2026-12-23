namespace KlubnikaCars;

public interface ISchoolPolicy
{
    void CheckSchedule(Lesson candidate, IReadOnlyList<Lesson> lessons);
    void CheckEnrollment(Lesson lesson, string studentId, IReadOnlyList<Enrollment> enrollments);
}

public class SchoolPolicy : ISchoolPolicy
{
    public void CheckSchedule(Lesson candidate, IReadOnlyList<Lesson> lessons)
    {
        foreach (var other in lessons)
        {
            if (other.Id == candidate.Id || other.Data.InstructorId != candidate.Data.InstructorId)
                continue;

            // Занятие можно начать ровно в минуту окончания предыдущего.
            if (candidate.Start < other.End && other.Start < candidate.End)
                throw new ConflictError($"Инструктор уже ведёт «{other.Data.Topic}» в это время.");
        }
    }

    public void CheckEnrollment(Lesson lesson, string studentId, IReadOnlyList<Enrollment> enrollments)
    {
        if (enrollments.Any(e => e.StudentId == studentId && e.LessonId == lesson.Id && e.CancelledAt == null))
            throw new ConflictError("Ученик уже записан на это занятие.");
        if (lesson.SeatsAvailable == 0)
            throw new ConflictError("Свободных мест нет.");
    }
}
