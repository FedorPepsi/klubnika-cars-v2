using Microsoft.Extensions.Caching.Memory;

namespace KlubnikaCars;

// Только для сайта. В локальных лабораторных у всех одно расписание.
public sealed class DemoSessions : IDisposable
{
    private const string Cookie = "klubnika_demo";
    private readonly MemoryCache schools = new(new MemoryCacheOptions { SizeLimit = 64 });

    public SchoolService Get(HttpContext context)
    {
        string? key = context.Request.Cookies[Cookie];
        if (!Guid.TryParseExact(key, "N", out _))
        {
            key = Guid.NewGuid().ToString("N");
            context.Response.Cookies.Append(Cookie, key, new CookieOptions
            {
                HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax, Path = "/"
            });
        }

        // Страница может одновременно запросить занятия, учеников и записи.
        lock (schools)
        {
            if (schools.TryGetValue(key, out SchoolService? school) && school != null)
                return school;

            school = Demo.CreateSchool(demoLimit: 100);
            Demo.Seed(school);
            var options = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(30))
                .SetSize(1);
            schools.Set(key, school, options);
            return school;
        }
    }

    public void Dispose() => schools.Dispose();
}
