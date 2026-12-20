using System.Collections.Concurrent;
using EduHub.Application;
using EduHub.Domain;

namespace EduHub.Infrastructure;

public class MemoryRepositories : IClubRepository, IMemberRepository, IEventRepository,
    IRegistrationRepository, ICheckInRepository, IUnitOfWork, IAttendanceReader
{
    private readonly ConcurrentDictionary<Guid, Club> clubs = new();
    private readonly ConcurrentDictionary<Guid, Member> members = new();
    private readonly ConcurrentDictionary<Guid, Event> events = new();
    private readonly ConcurrentDictionary<Guid, Registration> registrations = new();
    private readonly ConcurrentDictionary<Guid, CheckIn> checkIns = new();

    Task<Club?> IClubRepository.GetAsync(Guid id, CancellationToken ct) => Task.FromResult(clubs.GetValueOrDefault(id));
    Task<Member?> IMemberRepository.GetAsync(Guid id, CancellationToken ct) => Task.FromResult(members.GetValueOrDefault(id));
    Task<Event?> IEventRepository.GetAsync(Guid id, CancellationToken ct) => Task.FromResult(events.GetValueOrDefault(id));
    Task<Registration?> IRegistrationRepository.GetAsync(Guid id, CancellationToken ct) => Task.FromResult(registrations.GetValueOrDefault(id));
    public Task<Registration?> FindAsync(Guid memberId, Guid eventId, CancellationToken ct)
        => Task.FromResult(registrations.Values.FirstOrDefault(x => x.MemberId == memberId && x.EventId == eventId));
    public Task<int> CountActiveAsync(Guid eventId, CancellationToken ct)
        => Task.FromResult(registrations.Values.Count(x => x.EventId == eventId && x.Status == RegistrationStatus.Registered));
    public Task<IReadOnlyList<Registration>> ListAsync(Guid eventId, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Registration>>(registrations.Values.Where(x => x.EventId == eventId).OrderBy(x => x.Id).ToList());
    public Task<bool> ExistsAsync(Guid registrationId, CancellationToken ct)
        => Task.FromResult(checkIns.Values.Any(x => x.RegistrationId == registrationId));

    public Task<Page<Club>> PageAsync(string? search, int page, int size, CancellationToken ct)
    {
        var query = clubs.Values.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        var all = query.OrderBy(x => x.Name).ThenBy(x => x.Id).ToList();
        return Task.FromResult(new Page<Club>(all.Skip(checked((page - 1) * size)).Take(size).ToList(), all.Count, page, size));
    }
    public Task<Page<Event>> PageAsync(Guid? clubId, string? search, int page, int size, CancellationToken ct)
    {
        var query = events.Values.AsEnumerable();
        if (clubId.HasValue) query = query.Where(x => x.ClubId == clubId.Value);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        var all = query.OrderBy(x => x.StartsAt).ThenBy(x => x.Id).ToList();
        return Task.FromResult(new Page<Event>(all.Skip(checked((page - 1) * size)).Take(size).ToList(), all.Count, page, size));
    }
    public Task AddAsync(Club x, CancellationToken ct) { clubs[x.Id] = x; return Task.CompletedTask; }
    public Task AddAsync(Member x, CancellationToken ct) { members[x.Id] = x; return Task.CompletedTask; }
    public Task AddAsync(Event x, CancellationToken ct) { events[x.Id] = x; return Task.CompletedTask; }
    public Task AddAsync(Registration x, CancellationToken ct) { registrations[x.Id] = x; return Task.CompletedTask; }
    public Task AddAsync(CheckIn x, CancellationToken ct) { checkIns[x.Id] = x; return Task.CompletedTask; }
    public Task SaveAsync(CancellationToken ct) => Task.CompletedTask;
    public Task<IReadOnlyList<AttendanceRow>> ReadAsync(CancellationToken ct)
    {
        var rows = events.Values.OrderBy(x => x.Name).Select(e =>
        {
            var active = registrations.Values.Where(r => r.EventId == e.Id && r.Status == RegistrationStatus.Registered).ToList();
            var ids = active.Select(r => r.Id).ToHashSet();
            return new AttendanceRow(e.Id, e.Name, active.Count, checkIns.Values.Count(c => ids.Contains(c.RegistrationId)));
        }).ToList();
        return Task.FromResult<IReadOnlyList<AttendanceRow>>(rows);
    }
}
