using Library.Api.Models;
using Library.Api.DTOs.MemberDto;

namespace Library.Api.Mappers;

public static class MemberMapper
{
    public static MemberDto toMemberDto(this Member member)
    {
        return new MemberDto
        {
            Name = member.Name,
            Email = member.Email,
            Status = member.Status,
            DateOfBirth = member.DateOfBirth
        };
    }
}