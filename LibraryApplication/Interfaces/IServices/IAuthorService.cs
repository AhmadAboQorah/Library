using LibraryApplication.Common;
using LibraryApplication.DTOs.AuthorDtos;

namespace LibraryApplication.Interfaces;

public interface IAuthorService
{
    Task<PagedResult<AuthorDto>> GetAllAsync(AuthorQueryParameters p);
    Task<AuthorDto> GetByIdAsync(int id);
    Task<AuthorDto> CreateAsync(SaveAuthorDto dto);
    Task<AuthorDto> UpdateAsync(int id, SaveAuthorDto dto);
    Task<AuthorProfileDto> GetProfileAsync(int id);
    Task DeleteAsync(int id);
}