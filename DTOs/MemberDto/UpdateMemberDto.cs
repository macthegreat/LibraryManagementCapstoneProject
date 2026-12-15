using Library.Api.Models;

namespace Library.Api.DTOs.MemberDto;

public record UpdateMemberDto(

    string Name,
    string Email,
    string PhoneNumber,
    string Password

);