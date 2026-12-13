using LibraryApplication.DTOs.AuthorDtos;
using LibraryApplication.DTOs.BookDtos;
using LibraryDomain.Entities;
using Mapster;

namespace LibraryApplication.Mapping;

public class BookMappingConfig : IRegister      // IRegister: واجهة Mapster لإعدادات تُكتشف تلقائياً
{
    public void Register(TypeAdapterConfig config)
    {
        // Entity → DTO: هنا الأسماء غير متطابقة، فنشرح للمكتبة كيف تحسب الحقلين
        config.NewConfig<Book, BookDto>()
            .Map(d => d.CategoryName, s => s.Category != null ? s.Category.Name : string.Empty)
            .Map(d => d.Authors, s => s.BookAuthors.Select(x => x.Author));

        // DTO → Entity للإنشاء: التنظيف وقاعدة "المتاح = الإجمالي"
        config.NewConfig<CreateBookDto, Book>()
            .Map(d => d.Title, s => s.Title.Trim())
            .Map(d => d.ISBN, s => s.ISBN.Trim())
            .Map(d => d.AvailableCopies, s => s.TotalCopies)
            .Ignore(d => d.BookAuthors);   // نضيفها يدوياً بعد إزالة التكرار
    }
}