using EduHub.Application;
using EduHub.Domain;
using Moq;
using Xunit;

namespace EduHub.Tests;

public class RegistrationHandlerTests
{
    private readonly Mock<IMemberRepository> members = new();
    private readonly Mock<IEventRepository> events = new();
    private readonly Mock<IRegistrationRepository> registrations = new();
    private readonly Mock<ICheckInRepository> checkIns = new();
    private readonly Mock<IUnitOfWork> work = new();
    private readonly Mock<IEventObserver> observer = new();
    private readonly Member member = Member.Create("An", "an@example.test");
    private readonly Event item = Event.Create(Guid.NewGuid(), "Workshop", DateTimeOffset.UtcNow, 2);
    private RegistrationHandler Handler => new(members.Object, events.Object, registrations.Object,
        checkIns.Object, work.Object, new EventPublisher([observer.Object]));

    private void ArrangeValid()
    {
        events.Setup(x => x.GetAsync(item.Id, default)).ReturnsAsync(item);
        members.Setup(x => x.GetAsync(member.Id, default)).ReturnsAsync(member);
    }

    [Fact]
    public async Task Register_WhenAvailable_SavesAndNotifies()
    {
        // Arrange
        ArrangeValid();
        // Act
        var result = await Handler.RegisterAsync(member.Id, item.Id, default);
        // Assert
        Assert.Equal(RegistrationStatus.Registered, result.Status);
        registrations.Verify(x => x.AddAsync(It.Is<Registration>(r => r.Id == result.Id), default), Times.Once);
        work.Verify(x => x.SaveAsync(default), Times.Once);
        observer.Verify(x => x.OnRegistered(It.IsAny<Registration>()), Times.Once);
    }

    [Fact]
    public async Task Register_MissingEvent_Throws()
    {
        // Arrange
        // Act
        var act = () => Handler.RegisterAsync(member.Id, item.Id, default);
        // Assert
        await Assert.ThrowsAsync<MissingException>(act);
        work.Verify(x => x.SaveAsync(default), Times.Never);
    }

    [Fact]
    public async Task Register_MissingMember_Throws()
    {
        // Arrange
        events.Setup(x => x.GetAsync(item.Id, default)).ReturnsAsync(item);
        // Act
        var act = () => Handler.RegisterAsync(member.Id, item.Id, default);
        // Assert
        await Assert.ThrowsAsync<MissingException>(act);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        // Arrange
        ArrangeValid();
        registrations.Setup(x => x.FindAsync(member.Id, item.Id, default))
            .ReturnsAsync(Registration.Create(member.Id, item.Id));
        // Act
        var act = () => Handler.RegisterAsync(member.Id, item.Id, default);
        // Assert
        await Assert.ThrowsAsync<ConflictException>(act);
        work.Verify(x => x.SaveAsync(default), Times.Never);
    }

    [Fact]
    public async Task Register_Full_Throws()
    {
        // Arrange
        ArrangeValid();
        registrations.Setup(x => x.CountActiveAsync(item.Id, default)).ReturnsAsync(2);
        // Act
        var act = () => Handler.RegisterAsync(member.Id, item.Id, default);
        // Assert
        await Assert.ThrowsAsync<ArgumentException>(act);
    }

    [Fact]
    public async Task Register_AfterCancellation_ReusesRegistration()
    {
        // Arrange
        ArrangeValid();
        var existing = Registration.Create(member.Id, item.Id);
        existing.Cancel();
        registrations.Setup(x => x.FindAsync(member.Id, item.Id, default)).ReturnsAsync(existing);
        // Act
        var result = await Handler.RegisterAsync(member.Id, item.Id, default);
        // Assert
        Assert.Equal(existing.Id, result.Id);
        Assert.Equal(RegistrationStatus.Registered, result.Status);
        registrations.Verify(x => x.AddAsync(It.IsAny<Registration>(), default), Times.Never);
    }

    [Fact]
    public async Task Cancel_WhenRegistered_Saves()
    {
        // Arrange
        var registration = Registration.Create(member.Id, item.Id);
        registrations.Setup(x => x.GetAsync(registration.Id, default)).ReturnsAsync(registration);
        // Act
        var result = await Handler.CancelAsync(registration.Id, default);
        // Assert
        Assert.Equal(RegistrationStatus.Cancelled, result.Status);
        work.Verify(x => x.SaveAsync(default), Times.Once);
    }

    [Fact]
    public async Task Cancel_AfterCheckIn_ThrowsConflict()
    {
        // Arrange
        var registration = Registration.Create(member.Id, item.Id);
        registrations.Setup(x => x.GetAsync(registration.Id, default)).ReturnsAsync(registration);
        checkIns.Setup(x => x.ExistsAsync(registration.Id, default)).ReturnsAsync(true);
        // Act
        var act = () => Handler.CancelAsync(registration.Id, default);
        // Assert
        await Assert.ThrowsAsync<ConflictException>(act);
    }

    [Fact]
    public async Task CheckIn_WhenRegistered_Saves()
    {
        // Arrange
        var registration = Registration.Create(member.Id, item.Id);
        registrations.Setup(x => x.GetAsync(registration.Id, default)).ReturnsAsync(registration);
        // Act
        var time = await Handler.CheckInAsync(registration.Id, default);
        // Assert
        Assert.NotEqual(default, time);
        checkIns.Verify(x => x.AddAsync(It.Is<CheckIn>(c => c.RegistrationId == registration.Id), default), Times.Once);
    }

    [Fact]
    public async Task CheckIn_WhenCancelled_Throws()
    {
        // Arrange
        var registration = Registration.Create(member.Id, item.Id);
        registration.Cancel();
        registrations.Setup(x => x.GetAsync(registration.Id, default)).ReturnsAsync(registration);
        // Act
        var act = () => Handler.CheckInAsync(registration.Id, default);
        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
        work.Verify(x => x.SaveAsync(default), Times.Never);
    }
}
