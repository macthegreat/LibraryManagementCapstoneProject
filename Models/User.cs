namespace Library.Api.Models;

public class User
{
    public int Id {get;set;} =Guid.NewGuid().ToString("N").Substring(0,4);

    public string FullName {get;set;}

    public string Email {get;set;}

    public string PasswordHash {get;set;}
    public string Role{get;set;}
    public bool IsActive{get;set;}=true;

    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
    
}