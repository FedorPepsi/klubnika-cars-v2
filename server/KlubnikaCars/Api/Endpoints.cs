using System.Text.Json;

namespace KlubnikaCars;

public static class Endpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/api/people", (SchoolService school) => new
        {
            students = school.Students.Select(x => new PersonDto(x.Id, x.Name)),
            instructors = school.Instructors.Select(x => new PersonDto(x.Id, x.Name))
        });

        app.MapGet("/api/lessons", (SchoolService school, string? q) => school.Find(q ?? "").Select(LessonDto.From));
        app.MapGet("/api/lessons/{id}", (SchoolService school, string id) => LessonDto.From(school.Get(id)));
        app.MapPost("/api/lessons", (SchoolService school, JsonElement body) =>
        {
            var lesson = school.Create(new Input(body).Lesson());
            return Results.Created($"/api/lessons/{lesson.Id}", LessonDto.From(lesson));
        });
        app.MapPatch("/api/lessons/{id}", (SchoolService school, string id, JsonElement body) =>
            LessonDto.From(school.Update(id, new Input(body).Lesson)));
        app.MapDelete("/api/lessons/{id}", (SchoolService school, string id) =>
        {
            school.Delete(id);
            return Results.NoContent();
        });

        app.MapGet("/api/enrollments", (SchoolService school) => school.Enrollments().Select(EnrollmentDto.From));
        app.MapGet("/api/enrollments/{id}", (SchoolService school, string id) => EnrollmentDto.From(school.GetEnrollment(id)));
        app.MapPost("/api/enrollments", (SchoolService school, JsonElement body) =>
        {
            var input = new Input(body).Enrollment();
            var entry = school.Enroll(input.LessonId, input.StudentId);
            return Results.Created($"/api/enrollments/{entry.Id}", EnrollmentDto.From(entry));
        });
        app.MapPost("/api/enrollments/{id}/cancel", (SchoolService school, string id) => EnrollmentDto.From(school.Cancel(id)));
        app.MapFallback(() => Results.NotFound(new ErrorDto("NOT_FOUND", "Маршрут не найден.")));
    }

    public static async Task HandleErrors(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception error) when (!context.Response.HasStarted)
        {
            var (status, response) = ToError(error);
            if (status == 500) Console.Error.WriteLine(error);
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(response);
        }
    }

    public static (int Status, ErrorDto Body) ToError(Exception error) => error switch
    {
        ValidationError e => (400, new ErrorDto(e.Code, e.Message, new() { [e.Field] = e.Message })),
        NotFoundError e => (404, new ErrorDto(e.Code, e.Message)),
        ConflictError e => (409, new ErrorDto(e.Code, e.Message)),
        BadHttpRequestException or JsonException => (400, new ErrorDto("VALIDATION", "Проверьте формат JSON.")),
        _ => (500, new ErrorDto("INTERNAL", "Внутренняя ошибка сервера."))
    };
}
