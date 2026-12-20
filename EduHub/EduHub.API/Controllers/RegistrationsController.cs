using EduHub.Application;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

public record RegisterRequest(Guid MemberId, Guid EventId);

[ApiController, Route("api/registrations")]
public class RegistrationsController(RegistrationHandler handler, IRegistrationRepository registrations) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<RegistrationDto>> Register(RegisterRequest request, CancellationToken ct)
    {
        var result = await handler.RegisterAsync(request.MemberId, request.EventId, ct);
        return Created($"/api/registrations/{result.Id}", result);
    }
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RegistrationDto>> Get(Guid id, CancellationToken ct)
        => Ok((await registrations.GetAsync(id, ct) ?? throw new MissingException("Không tìm thấy đăng ký.")).Dto());
    [HttpGet("event/{eventId:guid}")]
    public async Task<IReadOnlyList<RegistrationDto>> List(Guid eventId, CancellationToken ct)
        => (await registrations.ListAsync(eventId, ct)).Select(x => x.Dto()).ToList();
    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<RegistrationDto>> Cancel(Guid id, CancellationToken ct)
        => Ok(await handler.CancelAsync(id, ct));
    [HttpPost("{id:guid}/check-in")]
    public async Task<ActionResult<object>> CheckIn(Guid id, CancellationToken ct)
        => Ok(new { checkedAt = await handler.CheckInAsync(id, ct) });
}
