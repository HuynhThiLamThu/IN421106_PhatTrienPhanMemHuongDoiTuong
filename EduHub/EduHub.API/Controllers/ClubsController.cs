using EduHub.Application;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController, Route("api/clubs")]
public class ClubsController(CreateClubHandler create, GetClubByIdHandler get, IClubRepository clubs) : ControllerBase
{
    [HttpGet]
    public async Task<Page<ClubDto>> List(string? search, int page = 1, int size = 10, CancellationToken ct = default)
    {
        Paging.Validate(page, size);
        var result = await clubs.PageAsync(search, page, size, ct);
        return new(result.Items.Select(x => x.Dto()).ToList(), result.Total, page, size);
    }
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClubDto>> Get(Guid id, CancellationToken ct) => Ok(await get.HandleAsync(id, ct));
    [HttpPost]
    public async Task<ActionResult<ClubDto>> Create(CreateClub request, CancellationToken ct)
    {
        var result = await create.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }
}

public static class Paging
{
    public static void Validate(int page, int size)
    {
        if (page < 1 || size < 1 || size > 100) throw new ArgumentException("Trang không hợp lệ.");
    }
}
