using CarDealership.Application;
using Microsoft.AspNetCore.Mvc;

namespace CarDealership.API.Controllers;

[ApiController]
[Route("api/cars")]
public class CarsController(DealershipService service) : ControllerBase
{
    [HttpGet]
    public Task<Page<CarDto>> List(string? search, int page = 1, int size = 10, CancellationToken ct = default)
        => service.ListCarsAsync(search, page, size, ct);

    [HttpGet("{id}")]
    public async Task<ActionResult<CarDto>> Get(string id, CancellationToken ct)
        => Ok(await service.GetCarAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<CarDto>> Create(CreateCar request, CancellationToken ct)
    {
        var car = await service.CreateCarAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = car.Id }, car);
    }

    [HttpPut("{id}/price")]
    public async Task<ActionResult<CarDto>> UpdatePrice(string id, PriceRequest request, CancellationToken ct)
        => Ok(await service.UpdatePriceAsync(id, request.Price, ct));

    [HttpPut("{id}")]
    public async Task<ActionResult<CarDto>> Update(string id, UpdateCarRequest request, CancellationToken ct)
        => Ok(await service.UpdateCarAsync(id, request.Brand, request.Model, request.Price, ct));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        await service.DeleteCarAsync(id, ct);
        return NoContent();
    }
}
public record PriceRequest(decimal Price);
public record UpdateCarRequest(string Brand, string Model, decimal Price);
