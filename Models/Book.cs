namespace Library.Api.Models;

public class Book
{
    public Guid Id {get;set;}=Guid().NewGuid();
    public string Title {get;set;}
    public Guid ISBN {get;set;}=Guid.NewGuid();
    public string Description{get;set;}
    public Guid AuthorId {get;set;}=Guid.NewGuid();
    public Guid CategoryId{get;set;} = Guid.NewGuid();
    public string? CoverImagePath{get;set;}
    public bool IsActive{get;set;}
    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
}