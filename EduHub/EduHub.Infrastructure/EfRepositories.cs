using EduHub.Application;
using EduHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure;

public class EfRepositories(EduHubDbContext db) : IClubRepository, IMemberRepository, IEventRepository,
    IRegistrationRepository, ICheckInRepository, IUnitOfWork
{
    Task<Club?> IClubRepository.GetAsync(Guid id, CancellationToken ct) => db.Clubs.FindAsync([id], ct).AsTask();
    Task<Member?> IMemberRepository.GetAsync(Guid id, CancellationToken ct) => db.Members.FindAsync([id], ct).AsTask();
    Task<Event?> IEventRepository.GetAsync(Guid id, CancellationToken ct) => db.Events.FindAsync([id], ct).AsTask();
    Task<Registration?> IRegistrationRepository.GetAsync(Guid id, CancellationToken ct) => db.Registrations.FindAsync([id], ct).AsTask();
    public Task<Registration?> FindAsync(Guid memberId, Guid eventId, CancellationToken ct)
        => db.Registrations.FirstOrDefaultAsync(x => x.MemberId == memberId && x.EventId == eventId, ct);
    public Task<int> CountActiveAsync(Guid eventId, CancellationToken ct)
        => db.Registrations.CountAsync(x => x.EventId == eventId && x.Status == RegistrationStatus.Registered, ct);
    public async Task<IReadOnlyList<Registration>> ListAsync(Guid eventId, CancellationToken ct)
        => await db.Registrations.Where(x => x.EventId == eventId).OrderBy(x => x.Id).ToListAsync(ct);
    public Task<bool> ExistsAsync(Guid registrationId, CancellationToken ct)
        => db.CheckIns.AnyAsync(x => x.RegistrationId == registrationId, ct);

    public async Task<Page<Club>> PageAsync(string? search, int page, int size, CancellationToken ct)
    {
        var query = db.Clubs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Name).ThenBy(x => x.Id).Skip(checked((page - 1) * size)).Take(size).ToListAsync(ct);
        return new(items, total, page, size);
    }
    public async Task<Page<Event>> PageAsync(Guid? clubId, string? search, int page, int size, CancellationToken ct)
    {
        var query = db.Events.AsNoTracking();
        if (clubId.HasValue) query = query.Where(x => x.ClubId == clubId.Value);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.StartsAt).ThenBy(x => x.Id).Skip(checked((page - 1) * size)).Take(size).ToListAsync(ct);
        return new(items, total, page, size);
    }
    public async Task AddAsync(Club item, CancellationToken ct) => await db.Clubs.AddAsync(item, ct);
    public async Task AddAsync(Member item, CancellationToken ct) => await db.Members.AddAsync(item, ct);
    public async Task AddAsync(Event item, CancellationToken ct) => await db.Events.AddAsync(item, ct);
    public async Task AddAsync(Registration item, CancellationToken ct) => await db.Registrations.AddAsync(item, ct);
    public async Task AddAsync(CheckIn item, CancellationToken ct) => await db.CheckIns.AddAsync(item, ct);
    public async Task SaveAsync(CancellationToken ct) => await db.SaveChangesAsync(ct);
}
