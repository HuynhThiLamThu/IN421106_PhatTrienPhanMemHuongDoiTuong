using EduHub.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EduHubDbContext>
{
    public EduHubDbContext CreateDbContext(string[] args)
        => new(new DbContextOptionsBuilder<EduHubDbContext>()
            .UseNpgsql("Host=localhost;Database=eduhub;Username=postgres").Options);
}
