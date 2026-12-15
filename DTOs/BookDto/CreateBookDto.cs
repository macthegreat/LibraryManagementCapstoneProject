using Library.Api.Models;

namespace Library.Api.DTOs.BookDto;

public class CreateBookDto
{
    
    public string Title {get;set;}
    public string Author {get;set;}
    public int NumberOfPages {get;set;}
    public string Edition {get;set;}
    public int NumberOfCopies {get; set;}
    public string Password {get;set;}

}
