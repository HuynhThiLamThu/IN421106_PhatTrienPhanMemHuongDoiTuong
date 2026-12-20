using EduHub.Domain;

namespace EduHub.Application;

public class CreateClubHandler(IClubRepository clubs, IUnitOfWork work)
{
    public async Task<ClubDto> HandleAsync(CreateClub command, CancellationToken ct)
    {
        var club = Club.Create(command.Name, command.Description);
        await clubs.AddAsync(club, ct);
        await work.SaveAsync(ct);
        return club.Dto();
    }
}

public class GetClubByIdHandler(IClubRepository clubs)
{
    public async Task<ClubDto> HandleAsync(Guid id, CancellationToken ct)
        => (await clubs.GetAsync(id, ct) ?? throw new MissingException("Không tìm thấy câu lạc bộ.")).Dto();
}

public class CreateMemberHandler(IMemberRepository members, IUnitOfWork work)
{
    public async Task<MemberDto> HandleAsync(CreateMember command, CancellationToken ct)
    {
        var member = Member.Create(command.Name, command.Email);
        await members.AddAsync(member, ct);
        await work.SaveAsync(ct);
        return member.Dto();
    }
}

public class CreateEventHandler(IClubRepository clubs, IEventRepository events, IUnitOfWork work)
{
    public async Task<EventDto> HandleAsync(CreateEvent command, CancellationToken ct)
    {
        _ = await clubs.GetAsync(command.ClubId, ct) ?? throw new MissingException("Không tìm thấy câu lạc bộ.");
        var item = Event.Create(command.ClubId, command.Name, command.StartsAt, command.Capacity);
        await events.AddAsync(item, ct);
        await work.SaveAsync(ct);
        return item.Dto();
    }
}

public class RegistrationHandler(IMemberRepository members, IEventRepository events,
    IRegistrationRepository registrations, ICheckInRepository checkIns, IUnitOfWork work, EventPublisher publisher)
{
    public async Task<RegistrationDto> RegisterAsync(Guid memberId, Guid eventId, CancellationToken ct)
    {
        var item = await events.GetAsync(eventId, ct) ?? throw new MissingException("Không tìm thấy sự kiện.");
        _ = await members.GetAsync(memberId, ct) ?? throw new MissingException("Không tìm thấy thành viên.");
        var existing = await registrations.FindAsync(memberId, eventId, ct);
        if (existing?.Status == RegistrationStatus.Registered) throw new ConflictException("Thành viên đã đăng ký.");
        if (!item.HasRoom(await registrations.CountActiveAsync(eventId, ct)))
            throw new ArgumentException("Sự kiện đã đạt giới hạn.");
        var registration = existing ?? Registration.Create(memberId, eventId);
        if (existing is null) await registrations.AddAsync(registration, ct);
        else registration.ReRegister();
        await work.SaveAsync(ct);
        publisher.Registered(registration);
        return registration.Dto();
    }

    public async Task<RegistrationDto> CancelAsync(Guid id, CancellationToken ct)
    {
        var registration = await registrations.GetAsync(id, ct) ?? throw new MissingException("Không tìm thấy đăng ký.");
        if (await checkIns.ExistsAsync(id, ct)) throw new ConflictException("Đăng ký đã được ghi nhận tham dự.");
        registration.Cancel();
        await work.SaveAsync(ct);
        return registration.Dto();
    }

    public async Task<DateTimeOffset> CheckInAsync(Guid id, CancellationToken ct)
    {
        var registration = await registrations.GetAsync(id, ct) ?? throw new MissingException("Không tìm thấy đăng ký.");
        if (await checkIns.ExistsAsync(id, ct)) throw new ConflictException("Đã ghi nhận tham dự.");
        var checkIn = CheckIn.Create(registration);
        await checkIns.AddAsync(checkIn, ct);
        await work.SaveAsync(ct);
        return checkIn.CheckedAt;
    }
}
