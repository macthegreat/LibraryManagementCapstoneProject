using Library.Api.Models;
using Library.Api.DTOs.BookDto;
using Library.Api.Data;
using Library.Api.DTOs.Query;

namespace Library.Api.Services.BookServices;

public class BookService : IBookService
{
    private static readonly List<Book> books = SeedData.books;
    private static int nextId = books.Max(b => b.Id) + 1;

    public List<Book> GetAllBooks(BookQuery query)
    {
        var result = books.Where(b => query.Title == null || b.Title == query.Title)
        .OrderBy(b => b.Title)
        .Skip((query.PageNumber - 1) * query.PageSize)
        .Take(query.PageSize)
        .ToList();
        return result;
    }
    public Book? GetBookById(int id)
    {
        var result = books.FirstOrDefault(b => b.Id == id);
        return result;
    }
    public Book? CreateBook(CreateBookDto bookDto)
    {
        var newBook = new Book
        {
            Id = nextId++,
            Title = bookDto.Title,
            Author = bookDto.Author,
            NumberOfPages = bookDto.NumberOfPages,
            Edition = bookDto.Edition,
            NumberOfCopies = bookDto.NumberOfCopies
        };
        books.Add(newBook);
        return newBook;
    }
    public Book? UpdateBook(int id, UpdateBookRequest bookDto)
    {
        var existingBook = books.FirstOrDefault(b => b.Id == id);
        if (existingBook == null)
        {
            return null;
        }

        existingBook.Title = bookDto.Title;
        existingBook.Author = bookDto.Author;
        existingBook.NumberOfPages = bookDto.NumberOfPages;
        existingBook.Edition = bookDto.Edition;
        existingBook.NumberOfCopies = bookDto.NumberOfCopies;

        return existingBook;
    }

    public void DeleteBook(int id)
    {
        var bookToDelete = books.FirstOrDefault(b => b.Id == id);
        if (bookToDelete != null)
        { 
            bookToDelete.NumberOfCopies--;
            if (bookToDelete.NumberOfCopies <= 0)
            {
                books.Remove(bookToDelete); 
            }
        }
    }

}