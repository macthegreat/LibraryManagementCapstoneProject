namespace Library.Api.Models;

public class Author
{
    public int Id {get; set;}=Guid.NewGuid().ToString("N").Substring(0, 4);

    public String Name {get;set;}

    public string? Biography {get;set;}

    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;

}