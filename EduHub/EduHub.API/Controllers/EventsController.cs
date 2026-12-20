using EduHub.Application;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController, Route("api/events")]
public class EventsController(CreateEventHandler create, IEventRepository events) : ControllerBase
{
    [HttpGet]
    public async Task<Page<EventDto>> List(Guid? clubId, string? search, int page = 1, int size = 10, CancellationToken ct = default)
    {
        Paging.Validate(page, size);
        var result = await events.PageAsync(clubId, search, page, size, ct);
        return new(result.Items.Select(x => x.Dto()).ToList(), result.Total, page, size);
    }
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EventDto>> Get(Guid id, CancellationToken ct)
        => Ok((await events.GetAsync(id, ct) ?? throw new MissingException("Không tìm thấy sự kiện.")).Dto());
    [HttpPost]
    public async Task<ActionResult<EventDto>> Create(CreateEvent request, CancellationToken ct)
    {
        var result = await create.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }
}
