using LibraryApplication.DTOs.BookDtos;
using MediatR;

namespace LibraryApplication.Features.Books.Commands.CreateBook;

public record CreateBookCommand(CreateBookDto Dto) : IRequest<int>;