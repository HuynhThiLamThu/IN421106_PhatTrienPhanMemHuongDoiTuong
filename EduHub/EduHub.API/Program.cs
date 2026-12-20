using EduHub.Application;
using EduHub.Infrastructure;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddScoped<CreateClubHandler>();
builder.Services.AddScoped<GetClubByIdHandler>();
builder.Services.AddScoped<CreateMemberHandler>();
builder.Services.AddScoped<CreateEventHandler>();
builder.Services.AddSingleton<MemoryRepositories>();
builder.Services.AddSingleton<IMemberRepository>(p => p.GetRequiredService<MemoryRepositories>());
builder.Services.AddSingleton<IEventRepository>(p => p.GetRequiredService<MemoryRepositories>());
builder.Services.AddSingleton<IUnitOfWork>(p => p.GetRequiredService<MemoryRepositories>());
builder.Services.AddScoped<IClubRepository>(p => new LoggingClubRepository(
    p.GetRequiredService<MemoryRepositories>(), p.GetRequiredService<ILogger<LoggingClubRepository>>()));

var app = builder.Build();
app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();

public partial class Program { }

public class DomainExceptionHandler(ILogger<DomainExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception error, CancellationToken ct)
    {
        var status = error switch
        {
            MissingException => 404,
            ConflictException => 409,
            ArgumentException or InvalidOperationException or OverflowException => 400,
            _ => 500
        };
        if (status == 500) logger.LogError(error, "Request failed");
        await Results.Problem(statusCode: status, detail: status == 500 ? null : error.Message).ExecuteAsync(context);
        return true;
    }
}
