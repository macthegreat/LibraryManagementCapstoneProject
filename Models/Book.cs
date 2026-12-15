namespace Library.Api.Models;

public class Book
{
    public int Id {get;set;}=Guid().NewGuid().ToString("N").Substring(0,4);
    public string Title {get;set;}
    public string ISBN {get;set;}=Guid.NewGuid().ToString("N");
    public string Description{get;set;}
    public string AuthorId {get;set;}=Guid.NewGuid().ToString("N").Substring(0,4);
    public string CategoryId{get;set;} = Guid.NewGuid().ToString("N").Substring(0,4);
    public string? CoverImagePath{get;set;}
    public bool IsActive{get;set;}
    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;

}