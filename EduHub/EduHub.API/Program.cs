using EduHub.Application;
using EduHub.Infrastructure;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Serilog;

if (args.Contains("--healthcheck"))
{
    using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
    try { return (await client.GetAsync("http://localhost:8080/healthz")).IsSuccessStatusCode ? 0 : 1; }
    catch { return 1; }
}
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, config) => config.ReadFrom.Configuration(context.Configuration).WriteTo.Console());
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddScoped<CreateClubHandler>();
builder.Services.AddScoped<GetClubByIdHandler>();
builder.Services.AddScoped<CreateMemberHandler>();
builder.Services.AddScoped<CreateEventHandler>();
builder.Services.AddScoped<RegistrationHandler>();
builder.Services.AddSingleton<NotificationServiceFactory>();
builder.Services.AddSingleton<IEventObserver, RegistrationObserver>();
builder.Services.AddSingleton<EventPublisher>();

var connection = builder.Configuration.GetConnectionString("EduHub");
if (string.IsNullOrWhiteSpace(connection))
{
    builder.Services.AddSingleton<MemoryRepositories>();
    builder.Services.AddSingleton<IMemberRepository>(p => p.GetRequiredService<MemoryRepositories>());
    builder.Services.AddSingleton<IEventRepository>(p => p.GetRequiredService<MemoryRepositories>());
    builder.Services.AddSingleton<IRegistrationRepository>(p => p.GetRequiredService<MemoryRepositories>());
    builder.Services.AddSingleton<ICheckInRepository>(p => p.GetRequiredService<MemoryRepositories>());
    builder.Services.AddSingleton<IUnitOfWork>(p => p.GetRequiredService<MemoryRepositories>());
    builder.Services.AddSingleton<IAttendanceReader>(p => p.GetRequiredService<MemoryRepositories>());
    builder.Services.AddScoped<IClubRepository>(p => new LoggingClubRepository(
        p.GetRequiredService<MemoryRepositories>(), p.GetRequiredService<ILogger<LoggingClubRepository>>()));
}
else
{
    builder.Services.AddDbContext<EduHubDbContext>(o => o.UseNpgsql(connection));
    builder.Services.AddScoped<EfRepositories>();
    builder.Services.AddScoped<IMemberRepository>(p => p.GetRequiredService<EfRepositories>());
    builder.Services.AddScoped<IEventRepository>(p => p.GetRequiredService<EfRepositories>());
    builder.Services.AddScoped<IRegistrationRepository>(p => p.GetRequiredService<EfRepositories>());
    builder.Services.AddScoped<ICheckInRepository>(p => p.GetRequiredService<EfRepositories>());
    builder.Services.AddScoped<IUnitOfWork>(p => p.GetRequiredService<EfRepositories>());
    builder.Services.AddScoped<IClubRepository>(p => new LoggingClubRepository(
        p.GetRequiredService<EfRepositories>(), p.GetRequiredService<ILogger<LoggingClubRepository>>()));
    builder.Services.AddScoped<IAttendanceReader>(_ => new AttendanceReader(connection));
}

var app = builder.Build();
app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.Use(async (context, next) =>
{
    var start = System.Diagnostics.Stopwatch.GetTimestamp();
    await next();
    app.Logger.LogInformation("{Method} {Path} returned {StatusCode} in {ElapsedMs} ms",
        context.Request.Method, context.Request.Path, context.Response.StatusCode,
        System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds);
});
app.MapControllers();
app.MapGet("/healthz", () => Results.Ok(new { status = "healthy" }));
using (var scope = app.Services.CreateScope())
{
    if (!string.IsNullOrWhiteSpace(connection))
        await scope.ServiceProvider.GetRequiredService<EduHubDbContext>().Database.MigrateAsync();
    if (builder.Configuration.GetValue<bool>("SeedData"))
        await SeedData.RunAsync(scope.ServiceProvider);
}
app.Run();
return 0;

public partial class Program { }

public class DomainExceptionHandler(ILogger<DomainExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception error, CancellationToken ct)
    {
        var status = error switch
        {
            MissingException => 404,
            ConflictException or DbUpdateException => 409,
            ArgumentException or InvalidOperationException or OverflowException => 400,
            _ => 500
        };
        if (status == 500) logger.LogError(error, "Request failed");
        else logger.LogWarning("Request returned {StatusCode}: {ErrorType}", status, error.GetType().Name);
        await Results.Problem(statusCode: status, title: status switch
        {
            404 => "Không tìm thấy", 409 => "Xung đột", 400 => "Dữ liệu không hợp lệ", _ => "Lỗi máy chủ"
        }, detail: status == 500 || error is DbUpdateException ? null : error.Message).ExecuteAsync(context);
        return true;
    }
}
