using Library.Api.Models;

namespace Library.Api.DTOs.Query;

public class MemberQuery
{
    public string? PhoneNumber {get;set;}
    public int PageNumber {get;set;} = 1;
    public int PageSize {get;set;} = 10;
}