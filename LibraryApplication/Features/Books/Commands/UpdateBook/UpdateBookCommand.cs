using LibraryApplication.DTOs.BookDtos;
using MediatR;

namespace LibraryApplication.Features.Books.Commands.UpdateBook;

public record UpdateBookCommand(int Id, UpdateBookDto Dto) : IRequest;