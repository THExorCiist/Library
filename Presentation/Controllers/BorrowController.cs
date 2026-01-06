using Application.Features.BorrowFeatures.Commands.CreateBorrow;
using Application.Features.BorrowFeatures.Commands.DeleteBorrow;
using Application.Features.BorrowFeatures.Commands.UpdateBorrow;
using Application.Features.BorrowFeatures.Queries.GetAllBorrows;
using Application.Features.BorrowFeatures.Queries.GetBorrowById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/borrow")]
public class BorrowsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BorrowsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBorrowDto dto)
    {
        var command = new CreateBorrowCommand(
            dto.MemberId,
            dto.BookId
        );

        var borrowId = await _mediator.Send(command);

        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateBorrowDto dto)
    {
        var command = new UpdateBorrowCommand (
            id,
            dto.DueDate,
            dto.BorrowDate
            );
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await _mediator.Send(new DeleteBorrowCommand(id));
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllBorrowQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var result = await _mediator.Send(new GetBorrowByIdQuery(id));
        return Ok(result);
    }
}