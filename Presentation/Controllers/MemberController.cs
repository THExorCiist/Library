using Application.Features.MemberFeatures.Commands.CreateMember;
using Application.Features.MemberFeatures.Commands.DeleteMember;
using Application.Features.MemberFeatures.Commands.UpdateMember;
using Application.Features.MemberFeatures.Queries.GetAllMembers;
using Application.Features.MemberFeatures.Queries.GetMemberById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/member")]
public class MemberController : ControllerBase
{
    private readonly IMediator _mediatR;
    public MemberController(IMediator mediatR)
    {
        _mediatR = mediatR;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMemberDto dto)
    {
        var command = new CreateMemberCommand(
            dto.Name,
            dto.LastName,
            dto.EmailAddress,
            dto.phoneNumber,
            dto.DateOfBirth
            );

        await _mediatR.Send(command);

        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id,[FromBody]UpdateMemberDto dto)
    {
        var command = new UpdateMemberCommand(
            id,
            dto.Name,
            dto.LastName,
            dto.PhoneNumber,
            dto.EmailAddress,
            dto.DateOfBirth
            );

        await _mediatR.Send(command);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await _mediatR.Send(new DeleteMemberCommand(id));
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediatR.Send(new GetAllMemberQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var result = await _mediatR.Send(new GetMemberByIdQuery(id));
        return Ok(result);
    }

}
