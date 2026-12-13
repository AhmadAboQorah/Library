using LibraryApplication.DTOs.AuthorDtos;
using LibraryDomain.Entities;
using Mapster;

namespace LibraryApplication.Mapping;

public class AuthorMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // Author -> AuthorDto: الأسماء متطابقة، لا حاجة لإعداد (Mapster يتصرف تلقائياً)

        // SaveAuthorDto -> Author: التنظيف (Trim) يتم هنا بدل تكراره في Create و Update
        config.NewConfig<SaveAuthorDto, Author>()
            .Map(d => d.Name, s => s.Name.Trim())
            .Map(d => d.Bio, s => s.Bio != null ? s.Bio.Trim() : null)
            .Map(d => d.Nationality, s => s.Nationality != null ? s.Nationality.Trim() : null);

        // Book -> AuthorBookDto: اسم التصنيف بدل رقمه
        config.NewConfig<Book, AuthorBookDto>()
            .Map(d => d.CategoryName, s => s.Category != null ? s.Category.Name : string.Empty);


        config.NewConfig<Author, AuthorProfileDto>()
            .Map(d => d.BooksCount, s => s.BookAuthors!.Count)
            .Map(d => d.Books, s => s.BookAuthors!
                              .Select(x => x.Book!)
                              .OrderBy(b => b.PublishYear));
    }
}