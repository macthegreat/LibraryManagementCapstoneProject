using Library.Api.Models;

namespace Library.Api.DTOs.AutherDto;

public class CreateAuthorRequest
{
    public string Name {get;set;}
    public string Biography {get;set;}
    
}