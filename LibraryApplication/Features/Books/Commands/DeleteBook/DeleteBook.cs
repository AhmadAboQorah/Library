using MediatR;

namespace LibraryApplication.Features.Books.Commands.DeleteBook;

public record DeleteBookCommand(int Id) : IRequest;