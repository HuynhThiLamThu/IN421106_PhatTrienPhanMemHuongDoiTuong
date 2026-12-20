using System.Net;
using System.Net.Http.Json;
using CarDealership.Application;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CarDealership.IntegrationTests;

public class CarsApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task List_Returns200()
    {
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/cars");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(await response.Content.ReadFromJsonAsync<Page<CarDto>>());
    }

    [Fact]
    public async Task Create_Returns201AndLocation()
    {
        using var client = factory.CreateClient();
        var id = Guid.NewGuid().ToString("N");
        var response = await client.PostAsJsonAsync("/api/cars", new CreateCar(id, "Honda", "City", 500m));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(response.Headers.Location)).StatusCode);
    }

    [Fact]
    public async Task GetMissing_Returns404()
    {
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/cars/does-not-exist");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
