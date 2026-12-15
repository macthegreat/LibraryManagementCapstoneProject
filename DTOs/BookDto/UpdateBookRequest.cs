using Library.Api.Models;

namespace Library.Api.DTOs.BookDto;

public record UpdateBookRequest(
    string Title,
    string Description,
    string CoverImagePath,
    bool IsActive
);
