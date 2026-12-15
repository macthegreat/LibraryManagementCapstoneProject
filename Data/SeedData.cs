using Library.Api.Models;

namespace Library.Api.Data;

public  class SeedData
{
    public static List<Book> books = new List<Book>
    {
      new Book {Id = 1, Title = "Born a Crime", Author = "Travor Noah", NumberOfPages =156, Edition= "2nd Edition", NumberOfCopies = 23 }        
    };

    public static List<Member> members = new List<Member>
    {
        new Member {Id = 1, Name = "John Doe", Email = "john.doe@example.com", PhoneNumber = "123-456-7890", DateOfBirth = new DateTime(1990, 1, 1) }
    };

    public static List<User> users = new List<User>
    {
        
    };
    public static List<Loan> loans =new List<Loan>
    {
        
    };

    public static List<Category> categories =new List<Category>
    {
        
    };

    public static List<Notification> notifications =new List<Notification>
    {
        
    };

    public static List<Author> authors = new List<Author>
    {
        
    };

}