using CarDealership.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DealershipDbContext>
{
    public DealershipDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DealershipDbContext>()
            .UseNpgsql("Host=localhost;Database=dealership;Username=postgres").Options;
        return new DealershipDbContext(options);
    }
}
