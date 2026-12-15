using Library.Api.Models;

namespace Library.Api.DTOs.Query;

public class BookQuery
{
    public string? Title {get;set;}
    public string? Author {get;set;}
    public int PageNumber {get;set;} = 1;
    public int PageSize {get;set;} = 10;
}