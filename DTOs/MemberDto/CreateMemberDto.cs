using Library.Api.Models;

namespace Library.Api.DTOs.MemberDto;

public class CreateMemberDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Password {get;set;}
    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;


}
