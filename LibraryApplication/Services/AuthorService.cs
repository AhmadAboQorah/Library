using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.AuthorDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryDomain.Entities;
using MapsterMapper;

namespace LibraryApplication.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _authors;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public AuthorService(IAuthorRepository authors, IUnitOfWork uow, IMapper mapper)
    {
        _authors = authors;
        _uow = uow;
        _mapper = mapper;
    }

    public Task<PagedResult<AuthorDto>> GetAllAsync(AuthorQueryParameters p) =>
        _authors.GetAllAsync(p);

    public async Task<AuthorDto> GetByIdAsync(int id)
    {
        var author = await _authors.GetByIdAsync(id)
            ?? throw new NotFoundException("Author not found.");
        return _mapper.Map<AuthorDto>(author);
    }

    public async Task<AuthorDto> CreateAsync(SaveAuthorDto dto)
    {
        var author = _mapper.Map<Author>(dto);      // Trim تمّ داخل AuthorMappingConfig
        await _authors.AddAsync(author);
        await _uow.SaveChangesAsync();
        return _mapper.Map<AuthorDto>(author);
    }

    public async Task<AuthorDto> UpdateAsync(int id, SaveAuthorDto dto)
    {
        var author = await _authors.GetByIdAsync(id)
            ?? throw new NotFoundException("Author not found.");

        _mapper.Map(dto, author);                   // ينسخ القيم فوق الكيان الموجود (EF يتتبعه)
        await _uow.SaveChangesAsync();
        return _mapper.Map<AuthorDto>(author);
    }

    public async Task DeleteAsync(int id)
    {
        var author = await _authors.GetByIdAsync(id)
            ?? throw new NotFoundException("Author not found.");

        if (await _authors.HasBooksAsync(id))
            throw new BusinessRuleException("This author has books. Remove or change those books first.");

        _authors.Remove(author);
        await _uow.SaveChangesAsync();
    }

    public async Task<AuthorProfileDto> GetProfileAsync(int id)
    {
        var a = await _authors.GetWithBooksAsync(id)
            ?? throw new NotFoundException("Author not found.");

        return _mapper.Map<AuthorProfileDto>(a);
    }
}
