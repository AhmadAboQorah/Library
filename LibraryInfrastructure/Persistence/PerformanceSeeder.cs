using Bogus;
using LibraryApplication.Interfaces;
using LibraryDomain.Entities;
using LibraryDomain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryInfrastructure.Persistence;

// Development-only. Fills the database with a large amount of fake data to measure performance.
public static class PerformanceSeeder
{
    private const int BatchSize = 1000;
    private const int CategoryCount = 30;
    private const int AuthorCount = 2000;
    private const int UserCount = 500;
    private const int BookCount = 50_000;
    private const int LoanCount = 100_000;

    public static async Task SeedAsync(LibraryDbcontext db, IPasswordHasher hasher, ILogger logger)
    {
        // Do not seed twice.
        if (await db.Books.CountAsync() >= BookCount)
        {
            logger.LogInformation("Performance data already exists. Skipping.");
            return;
        }

        logger.LogInformation("Seeding performance data...");
        Randomizer.Seed = new Random(12345);   // same data every time
        var faker = new Faker("en");

        // Categories
        db.Categories.AddRange(Enumerable.Range(1, CategoryCount)
            .Select(i => new Category { Name = $"Perf Category {i:00}" }));
        await FlushAsync(db);

        // Authors
        for (var i = 1; i <= AuthorCount; i++)
        {
            db.Authors.Add(new Author
            {
                Name = faker.Name.FullName(),
                Nationality = faker.Address.Country(),
                Bio = faker.Lorem.Sentence()
            });
            if (i % BatchSize == 0) await FlushAsync(db);
        }
        await FlushAsync(db);

        // Users. Hash ONCE: BCrypt is slow on purpose, 500 hashes would take a long time.
        var passwordHash = hasher.Hash("Perf@123");
        for (var i = 1; i <= UserCount; i++)
        {
            db.Users.Add(new User
            {
                FullName = faker.Name.FullName(),
                Email = $"perf.user{i}@perf.local",
                PasswordHash = passwordHash,
                Role = UserRole.User
            });
        }
        await FlushAsync(db);

        var categoryIds = await db.Categories.Where(c => c.Name.StartsWith("Perf Category"))
            .Select(c => c.Id).ToListAsync();
        var authorIds = await db.Authors.Select(a => a.Id).ToListAsync();
        var userIds = await db.Users.Where(u => u.Email.EndsWith("@perf.local"))
            .Select(u => u.Id).ToListAsync();

        // Books (with 1 to 3 authors each)
        for (var i = 1; i <= BookCount; i++)
        {
            var copies = faker.Random.Int(1, 10);
            var book = new Book
            {
                Title = $"{faker.Commerce.ProductAdjective()} {faker.Hacker.Noun()} {faker.Random.Int(1, 999)}",
                ISBN = $"978{i:0000000000}",            // unique, 13 characters
                PublishYear = faker.Random.Int(1950, 2025),
                TotalCopies = copies,
                AvailableCopies = copies,                // not matched with the active loans, fine for read tests
                CategoryId = faker.PickRandom(categoryIds),
                Priority = faker.PickRandom<BookPriority>()
            };
            foreach (var authorId in faker.PickRandom(authorIds, faker.Random.Int(1, 3)).Distinct())
                book.BookAuthors.Add(new BookAuthor { AuthorId = authorId });

            db.Books.Add(book);
            if (i % BatchSize == 0) await FlushAsync(db);
        }
        await FlushAsync(db);

        // Loans
        var bookIds = await db.Books.Select(b => b.Id).ToListAsync();
        var now = DateTime.UtcNow;
        for (var i = 1; i <= LoanCount; i++)
        {
            var loanDate = now.AddDays(-faker.Random.Int(1, 365)).AddMinutes(-faker.Random.Int(0, 1439));
            DateTime? returnDate = null;
            if (faker.Random.Bool(0.7f))                  // 70% returned, 30% still active or overdue
            {
                var returned = loanDate.AddDays(faker.Random.Int(1, 25));
                returnDate = returned > now ? now : returned;
            }

            db.Loans.Add(new Loan
            {
                BookId = faker.PickRandom(bookIds),
                UserId = faker.PickRandom(userIds),
                LoanDate = loanDate,
                DueDate = loanDate.AddDays(14),
                ReturnDate = returnDate
            });
            if (i % BatchSize == 0) await FlushAsync(db);
        }
        await FlushAsync(db);

        logger.LogInformation("Performance data seeded.");
    }

    // Save one batch, then forget the tracked entities so memory does not keep growing.
    private static async Task FlushAsync(LibraryDbcontext db)
    {
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }
}