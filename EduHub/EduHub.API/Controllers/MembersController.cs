using EduHub.Application;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController, Route("api/members")]
public class MembersController(CreateMemberHandler create, IMemberRepository members) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MemberDto>> Get(Guid id, CancellationToken ct)
        => Ok((await members.GetAsync(id, ct) ?? throw new MissingException("Không tìm thấy thành viên.")).Dto());
    [HttpPost]
    public async Task<ActionResult<MemberDto>> Create(CreateMember request, CancellationToken ct)
    {
        var result = await create.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }
}
