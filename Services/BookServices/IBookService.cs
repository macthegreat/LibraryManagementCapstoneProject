using Library.Api.DTOs.BookDto;
using Library.Api.Models;
using Library.Api.DTOs.Query;

namespace Library.Api.Services.BookServices;

public interface IBookService
{
    List<Book> GetAllBooks(BookQuery query);
    Book?  GetBookById(int id);
    Book? CreateBook(CreateBookDto bookDto);
    Book? UpdateBook(int id, UpdateBookRequest updateBookRequest);
    void DeleteBook(int id);
}