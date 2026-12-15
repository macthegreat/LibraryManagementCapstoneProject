namespace Library.Api.Models;

public class Category
{
    public int Id {get;set;} =Guid.NewGuid().ToString("N").Substring(1,4);
    public string Name {get;set;}
    public string Description {get;set;}
    public bool IsActive {get;set;}=true;
    
}