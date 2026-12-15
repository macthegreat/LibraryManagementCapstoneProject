using Library.Api.Models;
using Library.Api.DTOs.Query;
using Library.Api.DTOs.MemberDto;

namespace Library.Api.Services.MemberServices;

public interface IMemberService
{
    List<Member> GetAllMembers(MemberQuery query);
    Member? GetMemberById(int id);
    Member? UpdateMemberInfo(int id, UpdateMemberDto updateMemberDto);
    Member CreateNewMember(CreateMemberDto createMemberDto);
    void DeleteMember(int id);

}