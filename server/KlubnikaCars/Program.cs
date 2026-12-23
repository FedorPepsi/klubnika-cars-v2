using KlubnikaCars;

const string address = "http://127.0.0.1:8080";
var school = Demo.CreateSchool();
bool firstLab = args.Contains("--lab1");
if (firstLab || args.Contains("--demo")) Demo.Seed(school, firstLab);

if (firstLab)
{
    int index = Array.IndexOf(args, "--export");
    if (index >= 0 && index + 1 >= args.Length)
    {
        Console.Error.WriteLine("После --export укажите путь к файлу.");
        Environment.ExitCode = 1;
        return;
    }
    try
    {
        Demo.ConsoleDemo(school, index >= 0 ? args[index + 1] : null);
    }
    catch (Exception error) when (error is IOException or UnauthorizedAccessException)
    {
        Console.Error.WriteLine("Не удалось записать JSON или журнал. Проверьте путь и права на папку.");
        Environment.ExitCode = 1;
    }
    return;
}

var builder = WebApplication.CreateBuilder();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull);
var app = builder.Build();
app.Use(Endpoints.HandleErrors);
Endpoints.Map(app, school);
foreach (var lesson in school.Find()) Console.WriteLine(lesson);
app.Run(address);
