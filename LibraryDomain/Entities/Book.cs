using LibraryDomain.Common;
using LibraryDomain.Enums;
using LibraryDomain.Events;

namespace LibraryDomain.Entities
{
    public class Book : BaseEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int PublishYear { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public ICollection<Loan>? Loans { get; set; }
        public BookPriority Priority { get; set; } = BookPriority.Medium;
        public void Borrow(int userId, DateTime dueDate)
        {
            if (AvailableCopies <= 0)
                throw new InvalidOperationException("No copies available.");

            AvailableCopies--;
            AddDomainEvent(new BookBorrowedEvent(Id, userId, dueDate, AvailableCopies));
        }

    }
}
