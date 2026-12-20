using EduHub.Domain;
using System.Globalization;

namespace EduHub.Application;

public interface IEventObserver { void OnRegistered(Registration registration); }

public class EventPublisher(IEnumerable<IEventObserver> observers)
{
    public void Registered(Registration registration)
    {
        foreach (var observer in observers) observer.OnRegistered(registration);
    }
}

public interface INotificationService { void Send(string message); }
public class ConsoleNotificationService : INotificationService
{
    public void Send(string message) => Console.WriteLine(message);
}
public class NotificationServiceFactory
{
    public INotificationService Create() => new ConsoleNotificationService();
}
public class RegistrationObserver(NotificationServiceFactory factory) : IEventObserver
{
    public void OnRegistered(Registration registration)
        => factory.Create().Send($"Đã đăng ký {registration.Id} cho sự kiện {registration.EventId}");
}

public interface IAttendanceFormatter { string Format(IReadOnlyList<AttendanceRow> rows); }
public class ConsoleAttendanceFormatter : IAttendanceFormatter
{
    public string Format(IReadOnlyList<AttendanceRow> rows)
        => string.Join(Environment.NewLine, rows.Select(x => $"{x.EventName}: {x.Attended}/{x.Registered}"));
}
public class CsvAttendanceFormatter : IAttendanceFormatter
{
    public string Format(IReadOnlyList<AttendanceRow> rows)
        => "Event,Registered,Attended" + Environment.NewLine + string.Join(Environment.NewLine,
            rows.Select(x => $"\"{x.EventName.Replace("\"", "\"\"")}\",{x.Registered.ToString(CultureInfo.InvariantCulture)},{x.Attended.ToString(CultureInfo.InvariantCulture)}"));
}
