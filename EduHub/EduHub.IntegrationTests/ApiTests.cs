using System.Net;
using System.Net.Http.Json;
using EduHub.Application;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace EduHub.IntegrationTests;

public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task ListClubs_Returns200()
    {
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/clubs?page=1&size=10");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(await response.Content.ReadFromJsonAsync<Page<ClubDto>>());
    }

    [Fact]
    public async Task CreateClub_Returns201()
    {
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/clubs", new CreateClub("CLB OOP", "Workshop"));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(response.Headers.Location)).StatusCode);
    }

    [Fact]
    public async Task GetMissingClub_Returns404()
    {
        using var client = factory.CreateClient();
        var response = await client.GetAsync($"/api/clubs/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Registration_CheckInAndReport_WorkTogether()
    {
        using var client = factory.CreateClient();
        var club = await (await client.PostAsJsonAsync("/api/clubs", new CreateClub("CLB Test", ""))).Content.ReadFromJsonAsync<ClubDto>();
        var member = await (await client.PostAsJsonAsync("/api/members", new CreateMember("An", "an@example.test"))).Content.ReadFromJsonAsync<MemberDto>();
        var item = await (await client.PostAsJsonAsync("/api/events", new CreateEvent(club!.Id, "Workshop", DateTimeOffset.UtcNow, 1))).Content.ReadFromJsonAsync<EventDto>();
        var request = new { memberId = member!.Id, eventId = item!.Id };
        var created = await client.PostAsJsonAsync("/api/registrations", request);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var registration = await created.Content.ReadFromJsonAsync<RegistrationDto>();
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/registrations", request)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsync($"/api/registrations/{registration!.Id}/check-in", null)).StatusCode);
        var rows = await client.GetFromJsonAsync<List<AttendanceRow>>("/api/reports/attendance");
        Assert.Equal(1, Assert.Single(rows!, x => x.EventId == item.Id).Attended);
    }
}
