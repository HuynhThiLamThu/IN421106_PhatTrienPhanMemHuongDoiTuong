using EduHub.Domain;

namespace EduHub.Application;

public record ClubDto(Guid Id, string Name, string Description);
public record MemberDto(Guid Id, string Name, string Email);
public record EventDto(Guid Id, Guid ClubId, string Name, DateTimeOffset StartsAt, int Capacity);
public record RegistrationDto(Guid Id, Guid MemberId, Guid EventId, RegistrationStatus Status);
public record Page<T>(IReadOnlyList<T> Items, int Total, int Number, int Size);
public record AttendanceRow(Guid EventId, string EventName, int Registered, int Attended);
public record CreateClub(string Name, string Description);
public record CreateMember(string Name, string Email);
public record CreateEvent(Guid ClubId, string Name, DateTimeOffset StartsAt, int Capacity);

public interface IClubRepository
{
    Task<Club?> GetAsync(Guid id, CancellationToken ct);
    Task<Page<Club>> PageAsync(string? search, int page, int size, CancellationToken ct);
    Task AddAsync(Club club, CancellationToken ct);
}
public interface IMemberRepository
{
    Task<Member?> GetAsync(Guid id, CancellationToken ct);
    Task AddAsync(Member member, CancellationToken ct);
}
public interface IEventRepository
{
    Task<Event?> GetAsync(Guid id, CancellationToken ct);
    Task<Page<Event>> PageAsync(Guid? clubId, string? search, int page, int size, CancellationToken ct);
    Task AddAsync(Event item, CancellationToken ct);
}
public interface IRegistrationRepository
{
    Task<Registration?> FindAsync(Guid memberId, Guid eventId, CancellationToken ct);
    Task<Registration?> GetAsync(Guid id, CancellationToken ct);
    Task<int> CountActiveAsync(Guid eventId, CancellationToken ct);
    Task<IReadOnlyList<Registration>> ListAsync(Guid eventId, CancellationToken ct);
    Task AddAsync(Registration registration, CancellationToken ct);
}
public interface ICheckInRepository
{
    Task<bool> ExistsAsync(Guid registrationId, CancellationToken ct);
    Task AddAsync(CheckIn checkIn, CancellationToken ct);
}
public interface IUnitOfWork { Task SaveAsync(CancellationToken ct); }
public interface IAttendanceReader { Task<IReadOnlyList<AttendanceRow>> ReadAsync(CancellationToken ct); }
public sealed class MissingException(string message) : Exception(message);
public sealed class ConflictException(string message) : Exception(message);

public static class Mapping
{
    public static ClubDto Dto(this Club x) => new(x.Id, x.Name, x.Description);
    public static MemberDto Dto(this Member x) => new(x.Id, x.Name, x.Email);
    public static EventDto Dto(this Event x) => new(x.Id, x.ClubId, x.Name, x.StartsAt, x.Capacity);
    public static RegistrationDto Dto(this Registration x) => new(x.Id, x.MemberId, x.EventId, x.Status);
}
