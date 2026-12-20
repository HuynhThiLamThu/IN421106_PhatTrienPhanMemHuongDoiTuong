using EduHub.Application;

public static class SeedData
{
    public static async Task RunAsync(IServiceProvider services)
    {
        var clubs = services.GetRequiredService<IClubRepository>();
        var page = await clubs.PageAsync("EduHub Demo", 1, 10, default);
        if (page.Items.Any(x => x.Name == "EduHub Demo")) return;
        var club = await services.GetRequiredService<CreateClubHandler>()
            .HandleAsync(new("EduHub Demo", "Câu lạc bộ mẫu"), default);
        await services.GetRequiredService<CreateMemberHandler>().HandleAsync(new("Sinh viên mẫu", "student@example.test"), default);
        await services.GetRequiredService<CreateEventHandler>()
            .HandleAsync(new(club.Id, "Workshop OOP", DateTimeOffset.UtcNow.AddDays(7), 50), default);
    }
}
