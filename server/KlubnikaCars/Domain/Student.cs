namespace KlubnikaCars;

public abstract class DrivingSchoolMember : IIdentifiable
{
    public string Id { get; }
    public string Name { get; }

    protected DrivingSchoolMember(string id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationError("name", "Укажите имя и фамилию.");
        Id = id;
        Name = name.Trim();
    }
}

public sealed class Student(string id, string name) : DrivingSchoolMember(id, name);

public sealed class Instructor : DrivingSchoolMember
{
    private const int MinimumExperience = 3;
    public int Experience { get; }

    public Instructor(string id, string name, int experience) : base(id, name)
    {
        if (experience < MinimumExperience)
            throw new ValidationError("experience", "Стаж инструктора должен быть не меньше трёх лет.");
        Experience = experience;
    }
}
