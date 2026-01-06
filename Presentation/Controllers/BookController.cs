using Application.Features.BookFeatures.Commands.CreateBook;
using Application.Features.BookFeatures.Commands.DeleteBook;
using Application.Features.BookFeatures.Commands.UpdateBook;
using Application.Features.BookFeatures.Queries.GetAllBooks;
using Application.Features.BookFeatures.Queries.GetBookById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Route("api/book")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly IMediator _mediator;
    public BookController(IMediator mediatR)
    {
        _mediator = mediatR;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
    {
        var command = new CreateBookCommand(
            dto.Name,
            dto.Author,
            dto.Publisher,
            dto.Genre,
            dto.PublicationDate
            );
      
        var result = await _mediator.Send(command);

        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id,[FromBody] UpdateBookDto dto)
    {
        var command = new UpdateBookCommand(
            id,
            dto.Name,
            dto.Author,
            dto.Publisher,
            dto.Genre,
            dto.PublicationDate
            );

        await _mediator.Send(command);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await _mediator.Send(new DeleteBookCommand(id));
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllBooksQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var result = await _mediator.Send(new GetBookByIdQuery(id));
        return Ok(result);
    }
}
