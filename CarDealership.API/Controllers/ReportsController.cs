using CarDealership.Application;
using Microsoft.AspNetCore.Mvc;

namespace CarDealership.API.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(IRevenueReader reader) : ControllerBase
{
    [HttpGet("revenue")]
    public Task<IReadOnlyList<RevenueDto>> Revenue(CancellationToken ct) => reader.ReadAsync(ct);
}
