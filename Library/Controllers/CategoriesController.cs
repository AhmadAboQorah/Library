using LibraryApplication.Authorization;
using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.CategoryDtos;
using LibraryApplication.Features.Categories.Commands.CreateCategory;
using LibraryApplication.Features.Categories.Commands.DeleteCategory;
using LibraryApplication.Features.Categories.Commands.UpdateCategory;
using LibraryApplication.Features.Categories.Queries.GetCategories;
using LibraryApplication.Features.Categories.Queries.GetCategoryById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ISender _sender;
    public CategoriesController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<PagedResult<CategoryDto>>> GetAll([FromQuery] CategoryQueryParameters query) =>
        Ok(await _sender.Send(new GetCategoriesQuery(query)));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id) =>
        Ok(await _sender.Send(new GetCategoryByIdQuery(id)));

    [HttpPost]
    [Authorize(policy: Policies.CanManageCatalog)]
    public async Task<ActionResult<CategoryDto>> Create(SaveCategoryDto dto)
    {
        var id = await _sender.Send(new CreateCategoryCommand(dto));
        var created = await _sender.Send(new GetCategoryByIdQuery(id));
        return CreatedAtAction(nameof(GetById), new { id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(policy: Policies.CanManageCatalog)]
    public async Task<ActionResult<CategoryDto>> Update(int id, SaveCategoryDto dto)
    {
        await _sender.Send(new UpdateCategoryCommand(id, dto));
        return Ok(await _sender.Send(new GetCategoryByIdQuery(id)));
    }

    [HttpDelete("{id:int}")]
    [Authorize(policy: Policies.CanManageCatalog)]
    public async Task<IActionResult> Delete(int id)
    {
        await _sender.Send(new DeleteCategoryCommand(id));
        return NoContent();
    }
}