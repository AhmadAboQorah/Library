using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.AuthorDtos;
using LibraryApplication.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _service;
    public AuthorsController(IAuthorService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<AuthorDto>>> GetAll([FromQuery] AuthorQueryParameters query) =>
        Ok(await _service.GetAllAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetById(int id) => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AuthorDto>> Create(SaveAuthorDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AuthorDto>> Update(int id, SaveAuthorDto dto) =>
        Ok(await _service.UpdateAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id:int}/profile")]
    [Authorize]
    public async Task<ActionResult<AuthorProfileDto>> GetProfile(int id) =>
        Ok(await _service.GetProfileAsync(id));
}
