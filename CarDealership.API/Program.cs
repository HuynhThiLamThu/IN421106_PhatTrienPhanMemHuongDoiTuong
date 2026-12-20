using CarDealership.Application;
using CarDealership.Infrastructure;
using CarDealership.Domain.Factories;
using CarDealership.Domain.Interfaces;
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
builder.Host.UseSerilog((context, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BusinessExceptionHandler>();
builder.Services.AddScoped<CarService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddSingleton<IOrderFactory, OrderFactory>();

var connection = builder.Configuration.GetConnectionString("Dealership");
if (string.IsNullOrWhiteSpace(connection))
{
    builder.Services.AddSingleton<MemoryRepositories>();
    builder.Services.AddSingleton<ICarRepository>(p => p.GetRequiredService<MemoryRepositories>());
    builder.Services.AddSingleton<ICustomerRepository>(p => p.GetRequiredService<MemoryRepositories>());
    builder.Services.AddSingleton<IOrderRepository>(p => p.GetRequiredService<MemoryRepositories>());
    builder.Services.AddSingleton<IUnitOfWork>(p => p.GetRequiredService<MemoryRepositories>());
    builder.Services.AddSingleton<IRevenueReader>(p => p.GetRequiredService<MemoryRepositories>());
}
else
{
    builder.Services.AddDbContext<DealershipDbContext>(o => o.UseNpgsql(connection));
    builder.Services.AddScoped<EfRepositories>();
    builder.Services.AddScoped<ICarRepository>(p => p.GetRequiredService<EfRepositories>());
    builder.Services.AddScoped<ICustomerRepository>(p => p.GetRequiredService<EfRepositories>());
    builder.Services.AddScoped<IOrderRepository>(p => p.GetRequiredService<EfRepositories>());
    builder.Services.AddScoped<IUnitOfWork>(p => p.GetRequiredService<EfRepositories>());
    builder.Services.AddScoped<IRevenueReader>(_ => new RevenueReader(connection));
}

var app = builder.Build();
app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.Use(async (context, next) =>
{
    var start = System.Diagnostics.Stopwatch.GetTimestamp();
    await next();
    app.Logger.LogInformation("{Method} {Path} responded {StatusCode} in {ElapsedMs} ms",
        context.Request.Method, context.Request.Path, context.Response.StatusCode,
        System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds);
});
app.MapControllers();
app.MapGet("/healthz", () => Results.Ok(new { status = "healthy" }));

using (var scope = app.Services.CreateScope())
{
    if (!string.IsNullOrWhiteSpace(connection))
        await scope.ServiceProvider.GetRequiredService<DealershipDbContext>().Database.MigrateAsync();
    if (builder.Configuration.GetValue<bool>("SeedData"))
    {
        var service = scope.ServiceProvider.GetRequiredService<CarService>();
        var customerService = scope.ServiceProvider.GetRequiredService<CustomerService>();
        try { await service.GetCarAsync("CAR001", default); }
        catch (MissingEntityException)
        {
            await service.CreateCarAsync(new("CAR001", "Toyota", "Camry", 850_000_000m), default);
            await customerService.CreateCustomerAsync(new("CUS001", "Nguyen Van A", "0900000000"), default);
        }
    }
}
app.Run();
return 0;

public partial class Program { }

public sealed class BusinessExceptionHandler(ILogger<BusinessExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var status = exception switch
        {
            MissingEntityException => StatusCodes.Status404NotFound,
            DuplicateEntityException or InvalidOperationException or DbUpdateException => StatusCodes.Status409Conflict,
            ArgumentException or OverflowException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };
        if (status >= 500) logger.LogError(exception, "Request failed");
        else logger.LogWarning("Request rejected with {StatusCode} and {ExceptionType}", status, exception.GetType().Name);
        context.Response.StatusCode = status;
        await Results.Problem(statusCode: status, title: status switch
        {
            400 => "Dữ liệu không hợp lệ",
            404 => "Không tìm thấy",
            409 => "Xung đột dữ liệu",
            _ => "Lỗi máy chủ"
        }, detail: status == 500 || exception is DbUpdateException ? null : exception.Message)
            .ExecuteAsync(context);
        return true;
    }
}
