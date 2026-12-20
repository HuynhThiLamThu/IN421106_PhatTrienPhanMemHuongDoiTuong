using EduHub.Domain;

var club = Club.Create("CLB Tin học", "Lập trình và công nghệ");
var member = Member.Create("An", "an@example.com");
var item = Event.Create(club.Id, "Workshop OOP", DateTimeOffset.UtcNow.AddDays(7), 30);
var registration = Registration.Create(member.Id, item.Id);
var checkIn = CheckIn.Create(registration);

var registrations = new[] { registration };
var checkIns = new[] { checkIn };
var active = registrations.Where(x => x.EventId == item.Id && x.Status == RegistrationStatus.Registered).ToList();
var attended = checkIns.Count(x => active.Any(r => r.Id == x.RegistrationId));
Console.WriteLine("Báo cáo tham dự");
Console.WriteLine($"{item.Name}: {attended}/{active.Count}");
