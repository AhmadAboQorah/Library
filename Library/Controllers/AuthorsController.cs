using LibraryApplication.Authorization;
using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.AuthorDtos;
using LibraryApplication.Features.Authors.Commands.CreateAuthor;
using LibraryApplication.Features.Authors.Commands.DeleteAuthor;
using LibraryApplication.Features.Authors.Commands.UpdateAuthor;
using LibraryApplication.Features.Authors.Queries.GetAuthorById;
using LibraryApplication.Features.Authors.Queries.GetAuthorProfile;
using LibraryApplication.Features.Authors.Queries.GetAuthors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController : ControllerBase
{
    private readonly ISender _sender;
    public AuthorsController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<PagedResult<AuthorDto>>> GetAll([FromQuery] AuthorQueryParameters query) =>
        Ok(await _sender.Send(new GetAuthorsQuery(query)));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetById(int id) =>
        Ok(await _sender.Send(new GetAuthorByIdQuery(id)));

    [HttpPost]
    [Authorize(policy: Policies.CanManageCatalog)]
    public async Task<ActionResult<AuthorDto>> Create(SaveAuthorDto dto)
    {
        var id = await _sender.Send(new CreateAuthorCommand(dto));
        var created = await _sender.Send(new GetAuthorByIdQuery(id));
        return CreatedAtAction(nameof(GetById), new { id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(policy: Policies.CanManageCatalog)]
    public async Task<ActionResult<AuthorDto>> Update(int id, SaveAuthorDto dto)
    {
        await _sender.Send(new UpdateAuthorCommand(id, dto));
        return Ok(await _sender.Send(new GetAuthorByIdQuery(id)));
    }

    [HttpDelete("{id:int}")]
    [Authorize(policy: Policies.CanManageCatalog)]
    public async Task<IActionResult> Delete(int id)
    {
        await _sender.Send(new DeleteAuthorCommand(id));
        return NoContent();
    }

    [HttpGet("{id:int}/profile")]
    [Authorize]
    public async Task<ActionResult<AuthorProfileDto>> GetProfile(int id) =>
        Ok(await _sender.Send(new GetAuthorProfileQuery(id)));
}