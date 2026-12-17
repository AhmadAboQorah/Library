using LibraryApplication.DTOs.BookDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces.IRepository;

namespace LibraryApplication.Features.Books;

public class BookRules
{
    private readonly IBookRepository _books;
    private readonly IAuthorRepository _authors;
    private readonly ICategoryRepository _categories;

    public BookRules(IBookRepository books, IAuthorRepository authors, ICategoryRepository categories)
    {
        _books = books;
        _authors = authors;
        _categories = categories;
    }

    public async Task ValidateAsync(CreateBookDto dto, List<int> authorIds, int? excludeBookId)
    {
        if (await _categories.GetByIdAsync(dto.CategoryId) == null)
            throw new BusinessRuleException("The selected category does not exist.");

        var found = await _authors.GetByIdsAsync(authorIds);
        if (found.Count != authorIds.Count)
            throw new BusinessRuleException("One or more selected authors do not exist.");

        if (await _books.IsbnExistsAsync(dto.ISBN.Trim(), excludeBookId))
            throw new BusinessRuleException("A book with this ISBN already exists.");
    }
}