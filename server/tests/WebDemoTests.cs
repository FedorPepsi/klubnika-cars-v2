using KlubnikaCars;
using Microsoft.AspNetCore.Http;

namespace School.Tests;

public class WebDemoTests
{
    [Fact]
    public void VisitorsHaveSeparateSchedules()
    {
        using var sessions = new DemoSessions();
        var browser = new DefaultHttpContext();
        var first = sessions.Get(browser);
        first.Enroll("l-3", "s-1");

        var reload = new DefaultHttpContext();
        reload.Request.Headers.Cookie = browser.Response.Headers.SetCookie.ToString().Split(';')[0];
        Assert.Equal(0, sessions.Get(reload).Get("l-3").SeatsAvailable);

        var second = sessions.Get(new DefaultHttpContext());
        Assert.Equal(1, second.Get("l-3").SeatsAvailable);
        Assert.Empty(second.Enrollments());
    }

    [Fact]
    public void DemoLimitDoesNotConsumeSeats()
    {
        var school = Demo.CreateSchool(demoLimit: 8);
        Demo.Seed(school);
        var first = school.Get("l-1");
        Assert.Throws<ConflictError>(() => school.Create(first.Data with { StartsAt = "2027-03-01T10:00" }));
        for (int i = 0; i < 8; i++)
        {
            var entry = school.Enroll(first.Id, "s-1");
            school.Cancel(entry.Id);
        }
        Assert.Throws<ConflictError>(() => school.Enroll(first.Id, "s-1"));
        Assert.Equal(first.SeatsAvailable, school.Get(first.Id).SeatsAvailable);
    }
}
