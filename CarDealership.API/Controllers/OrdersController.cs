using CarDealership.Application;
using Microsoft.AspNetCore.Mvc;

namespace CarDealership.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(DealershipService service) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> Get(string id, CancellationToken ct)
        => Ok(await service.GetOrderAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrder request, CancellationToken ct)
    {
        var order = await service.CreateOrderAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
    }

    [HttpPost("{id}/confirm")]
    public async Task<ActionResult<OrderDto>> Confirm(string id, CancellationToken ct)
        => Ok(await service.ChangeOrderAsync(id, true, ct));

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(string id, CancellationToken ct)
        => Ok(await service.ChangeOrderAsync(id, false, ct));
}
