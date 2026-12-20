using EduHub.Application;
using EduHub.Infrastructure;

var store = new MemoryRepositories();
var club = await new CreateClubHandler(store, store).HandleAsync(new("CLB Công nghệ", "Sinh hoạt lập trình"), default);
var member = await new CreateMemberHandler(store, store).HandleAsync(new("Nguyen An", "an@example.test"), default);
var item = await new CreateEventHandler(store, store, store)
    .HandleAsync(new(club.Id, "Workshop OOP", DateTimeOffset.UtcNow.AddDays(7), 50), default);
var handler = new RegistrationHandler(store, store, store, store, store,
    new EventPublisher([new RegistrationObserver(new NotificationServiceFactory())]));
var registration = await handler.RegisterAsync(member.Id, item.Id, default);
await handler.CheckInAsync(registration.Id, default);
var rows = await store.ReadAsync(default);
Console.WriteLine("Báo cáo tham dự");
Console.WriteLine(new ConsoleAttendanceFormatter().Format(rows));
Console.WriteLine(new CsvAttendanceFormatter().Format(rows));
