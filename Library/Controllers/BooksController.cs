using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.BookDtos;
using LibraryApplication.Features.Books.Commands.CreateBook;
using LibraryApplication.Features.Books.Commands.DeleteBook;
using LibraryApplication.Features.Books.Commands.UpdateBook;
using LibraryApplication.Features.Books.Queries.GetBookById;
using LibraryApplication.Features.Books.Queries.GetBooks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Library.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly ISender _sender;
    public BooksController(ISender sender) => _sender = sender;

    // GET /api/books?page=1&pageSize=10&search=...&categoryId=1&sortBy=title&sortDirection=asc
    // BookQueryParametersValidator still runs through ValidationFilter
    [HttpGet]
    public async Task<ActionResult<PagedResult<BookDto>>> GetAll([FromQuery] BookQueryParameters query) =>
        Ok(await _sender.Send(new GetBooksQuery(query)));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id) =>
        Ok(await _sender.Send(new GetBookByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BookDto>> Create(CreateBookDto dto)
    {
        var id = await _sender.Send(new CreateBookCommand(dto));
        var created = await _sender.Send(new GetBookByIdQuery(id));
        return CreatedAtAction(nameof(GetById), new { id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BookDto>> Update(int id, UpdateBookDto dto)
    {
        await _sender.Send(new UpdateBookCommand(id, dto));
        return Ok(await _sender.Send(new GetBookByIdQuery(id)));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _sender.Send(new DeleteBookCommand(id));
        return NoContent();
    }
}