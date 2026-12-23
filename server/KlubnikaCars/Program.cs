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

bool webDemo = args.Contains("--web-demo");
var builder = WebApplication.CreateBuilder();
if (webDemo)
{
    builder.Services.AddSingleton<DemoSessions>();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped(services =>
    {
        var context = services.GetRequiredService<IHttpContextAccessor>().HttpContext!;
        return services.GetRequiredService<DemoSessions>().Get(context);
    });
}
else
{
    builder.Services.AddSingleton(school);
}
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull);
var app = builder.Build();
app.Use(Endpoints.HandleErrors);
if (webDemo)
{
    // Выдаём cookie при загрузке страницы, до запросов из React.
    app.UseDefaultFiles();
    app.Use(async (context, next) =>
    {
        if (context.Request.Path == "/index.html")
            context.RequestServices.GetRequiredService<SchoolService>();
        await next(context);
    });
    app.UseStaticFiles();
    app.UseRouting();
}
Endpoints.Map(app);
foreach (var lesson in school.Find()) Console.WriteLine(lesson);
app.Run(address);
