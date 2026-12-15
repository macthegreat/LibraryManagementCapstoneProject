using Library.Api.Models;
using Library.Api.DTOs.AutherDto;

namespace Library.Api.Services.AuthorServices;

public interface IAuthorService
{
   List<Author> GetAllAuthors();

   Author? GetAuthorById(int id);

   Author? CreateNewAuthor(CreateAuthorRequest createAuthorDto);

   Author? UpdateAuthor(int id , UpdateAuthorRequest updateAuthorRequest);

   void DeleteAuthor(int id);

}