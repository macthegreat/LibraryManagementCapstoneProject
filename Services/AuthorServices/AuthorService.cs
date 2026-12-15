using Library.Api.Models;
using Library.Api.DTOs.AutherDto;

namespace Library.Api.Services.AuthorServices;

public class AuthorService : IAuthorService
{
    private static readonly List<Author> authors = SeedData.authors;

    public List<Author> GetAllAuthors()
    {
        return authors.ToList();
    }
    public Author? GetAuthorById(int id)
    {
        var result = authors.FirstOrDefault(a => a.Id == id);
        return result;   
    }
    public Author? CreateNewAuthor(CreateAuthorRequest createAuthorRequest)
    {
        var newAuthor = new Author
        {
            Name = createAuthorRequest.Name,
            Biography = createAuthorRequest.Biography
        };
        authors.Add(newAuthor);
        return newAuthor;
    }
    public Author? UpdateAuthor(int id, UpdateAuthorRequest updateAuthorRequest)
    {
        var existingAuthor = authors.FirstOrDefault(a => a.Id == id);
        if(existingAuthor == null)
        {
            return null;
        }

        existingAuthor.Name = updateAuthorRequest.Name;
        existingAuthor.Biography = updateAuthorRequest.Biography;

        return existingAuthor;
    }

    public void DeleteAuthor(int id)
    {
        var deletedAuthor = authors.FirstOrDefault(a => a.Id ==id);
        if(deletedAuthor != null)
        {
            authors.Remove(deletedAuthor);
        }
    }
}