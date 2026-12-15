using Library.Api.Models;
using Library.Api.DTOs.MemberDto;

namespace Library.Api.DTOs.MemberDto;

public class MemberDto
{
    public string Name {get;set;}
    public string Email {get;set;}
    public bool Status {get;set;}
    public DateTime DateOfBirth {get;set;}
}