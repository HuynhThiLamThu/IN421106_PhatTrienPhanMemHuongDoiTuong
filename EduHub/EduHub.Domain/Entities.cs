namespace EduHub.Domain;

public enum RegistrationStatus { Registered, Cancelled }

public class Member
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = "";
    public string Email { get; private set; } = "";
    private Member() { }
    public static Member Create(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Tên thành viên không được trống.");
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email không được trống.");
        return new() { Id = Guid.NewGuid(), Name = name.Trim(), Email = email.Trim() };
    }
}

public class Club
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = "";
    public string Description { get; private set; } = "";
    private Club() { }
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Tên câu lạc bộ không được trống.");
        if (name.Trim().Length > 100) throw new ArgumentException("Tên câu lạc bộ tối đa 100 ký tự.");
        return new() { Id = Guid.NewGuid(), Name = name.Trim(), Description = description?.Trim() ?? "" };
    }
}

public class Event
{
    public Guid Id { get; private set; }
    public Guid ClubId { get; private set; }
    public string Name { get; private set; } = "";
    public DateTimeOffset StartsAt { get; private set; }
    public int Capacity { get; private set; }
    private Event() { }
    public static Event Create(Guid clubId, string name, DateTimeOffset startsAt, int capacity)
    {
        if (clubId == Guid.Empty) throw new ArgumentException("Thiếu mã câu lạc bộ.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Tên sự kiện không được trống.");
        if (capacity < 1) throw new ArgumentException("Sức chứa phải lớn hơn 0.");
        return new() { Id = Guid.NewGuid(), ClubId = clubId, Name = name.Trim(), StartsAt = startsAt.ToUniversalTime(), Capacity = capacity };
    }
    public bool HasRoom(int activeRegistrations) => activeRegistrations >= 0 && activeRegistrations < Capacity;
}

public class Registration
{
    public Guid Id { get; private set; }
    public Guid MemberId { get; private set; }
    public Guid EventId { get; private set; }
    public RegistrationStatus Status { get; private set; }
    private Registration() { }
    public static Registration Create(Guid memberId, Guid eventId)
    {
        if (memberId == Guid.Empty || eventId == Guid.Empty) throw new ArgumentException("Thiếu thành viên hoặc sự kiện.");
        return new() { Id = Guid.NewGuid(), MemberId = memberId, EventId = eventId, Status = RegistrationStatus.Registered };
    }
    public void Cancel() => Status = RegistrationStatus.Cancelled;
    public void ReRegister() => Status = RegistrationStatus.Registered;
}

public class CheckIn
{
    public Guid Id { get; private set; }
    public Guid RegistrationId { get; private set; }
    public DateTimeOffset CheckedAt { get; private set; }
    private CheckIn() { }
    public static CheckIn Create(Registration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);
        if (registration.Status != RegistrationStatus.Registered)
            throw new InvalidOperationException("Chỉ thành viên đã đăng ký mới được ghi nhận tham dự.");
        return new() { Id = Guid.NewGuid(), RegistrationId = registration.Id, CheckedAt = DateTimeOffset.UtcNow };
    }
}
