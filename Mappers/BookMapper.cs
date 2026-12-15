using Library.Api.Models;
using Library.Api.DTOs.BookDto;

namespace Library.Api.Mappers;

public static class BookMapper
{
    public static BookDto tobookDto(this Book book)
    {
        return new BookDto
        {
          Id = book.Id,
          Title = book.Title,
          Author = book.Author,
          NumberOfPages = book.NumberOfPages,
          Edition = book.Edition,
          NumberOfCopies = book.NumberOfCopies
        };
    }
}