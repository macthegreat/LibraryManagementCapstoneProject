namespace Library.Api.Models;

public class Member
{
    
    public int Id {get;set;}
    public string Name {get;set;}
    public string Email {get;set;}
    public string PhoneNumber {get;set;}
    public string Password {get;set;}
    public bool Status {get;set;} = true;
    public DateTime DateOfBirth {get;set;}

}