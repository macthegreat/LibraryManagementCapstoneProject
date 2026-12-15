// using Library.Api.Models;
// using Library.Api.DTOs.BookDto;
// using Library.Api.Services.BookServices;
// using Microsoft.AspNetCore.Mvc;
// using Library.Api.DTOs.Query;

// namespace Library.Api.Controllers.BookController;

// [ApiController]
// [Route("api/[controller]")]

// public class BookController : ControllerBase
// {
//     private readonly IBookService _bookService;
//     public BookController(IBookService bookService)
//     {
//         _bookService = bookService;
//     }

//     [HttpGet()]
//     public IActionResult GetAllBooks([FromQuery] BookQuery query)
//     {
//         var books = _bookService.GetAllBooks(query);
//         return Ok(books);
//     }

//     [HttpGet("{id}")]
//     public IActionResult GetBookById(int id)
//     {
//         var book = _bookService.GetBookById(id);
//         if (book == null)
//         {
//             return NotFound();
//         }
//         return Ok(book);
//     }

//     [HttpPost()]
//     public IActionResult CreateBook(CreateBookDto bookDto)
//     {
//         var newBook = _bookService.CreateBook(bookDto);
//         return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
//     }

//     [HttpPut("{id}")]
//     public IActionResult UpdateBook(int id, CreateBookDto bookDto)
//     {
//         var updatedBook = _bookService.UpdateBook(id, bookDto);
//         if (updatedBook == null)
//         {
//             return NotFound();
//         }
//         return Ok(updatedBook);
//     }

//     [HttpDelete("{id}")]
//     public IActionResult DeleteBook(int id)
//     {
//         var book = _bookService.GetBookById(id);
//         if (book == null)
//         {
//             return NotFound();  
//     }
//         _bookService.DeleteBook(id);
//         return NoContent();
//     }
// }