using EduHub.Application;
using EduHub.Domain;
using Microsoft.Extensions.Logging;

namespace EduHub.Infrastructure;

public class LoggingClubRepository(IClubRepository inner, ILogger<LoggingClubRepository> logger) : IClubRepository
{
    public Task<Club?> GetAsync(Guid id, CancellationToken ct)
    {
        logger.LogInformation("Reading club {ClubId}", id);
        return inner.GetAsync(id, ct);
    }
    public Task<Page<Club>> PageAsync(string? search, int page, int size, CancellationToken ct)
    {
        logger.LogInformation("Listing clubs on page {Page}", page);
        return inner.PageAsync(search, page, size, ct);
    }
    public Task AddAsync(Club club, CancellationToken ct)
    {
        logger.LogInformation("Adding club {ClubId}", club.Id);
        return inner.AddAsync(club, ct);
    }
}
