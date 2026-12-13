using LibraryApplication.Common;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.BookDtos;
using LibraryDomain.Entities;

namespace LibraryApplication.Interfaces.IRepository
{
    public interface IBookRepository
    {
        Task<PagedResult<BookDto>> SearchAsync(BookQueryParameters p);
        Task<Book?> GetByIdAsync(int id, bool track = false);
        Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null);
        Task<bool> HasLoansAsync(int bookId);
        Task AddAsync(Book book);
        void Remove(Book book);
    }
}