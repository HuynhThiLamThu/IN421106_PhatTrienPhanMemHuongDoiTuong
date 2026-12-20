using EduHub.Application;
using EduHub.Domain;
using Xunit;

namespace EduHub.Tests;

public class DomainTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(49, true)]
    [InlineData(50, false)]
    [InlineData(51, false)]
    [InlineData(-1, false)]
    public void HasRoom_AtBoundary_ReturnsExpected(int count, bool expected)
    {
        // Arrange
        var item = Event.Create(Guid.NewGuid(), "Workshop", DateTimeOffset.UtcNow, 50);
        // Act
        var result = item.HasRoom(count);
        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Club_WithBlankName_Throws()
    {
        // Arrange
        var act = () => Club.Create(" ", "description");
        // Act and assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void CheckIn_WhenCancelled_Throws()
    {
        // Arrange
        var registration = Registration.Create(Guid.NewGuid(), Guid.NewGuid());
        registration.Cancel();
        // Act
        var act = () => CheckIn.Create(registration);
        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void Csv_WhenNameContainsQuotes_EscapesQuotes()
    {
        // Arrange
        var rows = new[] { new AttendanceRow(Guid.NewGuid(), "Workshop \"OOP\"", 2, 1) };
        // Act
        var csv = new CsvAttendanceFormatter().Format(rows);
        // Assert
        Assert.Contains("\"Workshop \"\"OOP\"\"\"", csv);
    }
}
