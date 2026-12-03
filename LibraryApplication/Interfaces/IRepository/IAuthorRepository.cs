using LibraryApplication.Common;
using LibraryApplication.DTOs.AuthorDtos;
using LibraryDomain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApplication.Interfaces.IRepository
{
    public interface IAuthorRepository
    {
        Task<PagedResult<AuthorDto>> GetAllAsync(AuthorQueryParameters p);
        Task<Author?> GetByIdAsync(int id);
        Task<List<Author>> GetByIdsAsync(IEnumerable<int> ids);
        Task<bool> HasBooksAsync(int authorId);
        Task AddAsync(Author author);
        Task<Author?> GetWithBooksAsync(int id);
        void Remove(Author author);
    }
}
