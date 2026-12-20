using CarDealership.Application;
using Microsoft.AspNetCore.Mvc;

namespace CarDealership.API.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController(DealershipService service) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> Get(string id, CancellationToken ct)
        => Ok(await service.GetCustomerAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CreateCustomer request, CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created, await service.CreateCustomerAsync(request, ct));
}
