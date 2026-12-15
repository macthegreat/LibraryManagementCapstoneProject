using Library.Api.Models;
using Library.Api.DTOs.Query;
using Library.Api.Data;
using System.Security.Cryptography;
using Library.Api.DTOs.MemberDto;



namespace Library.Api.Services.MemberServices;

public class MemberService : IMemberService
{
    private static readonly List<Member> members = SeedData.members;
    public  static  int _NextId = members.Max(b => b.Id) + 1;

    public List<Member> GetAllMembers(MemberQuery query)
    {
        var allMember = members.Where(m => query.PhoneNumber == null || m.PhoneNumber == query.PhoneNumber)
        .Where(m => m.Status == true)
        .OrderBy(m => m.Id)
        .Skip((query.PageNumber - 1) * query.PageSize)
        .Take(query.PageSize)
        .ToList();

        return allMember;
    }

    public Member? GetMemberById(int id)
    {
        var result = members.FirstOrDefault(m => m.Id == id);
        return result;
    }

    public Member? CreateNewMember(CreateMemberDto createMemberDto)
    {
        var newMember = new Member
        {

            Id = _NextId++,
            Name = createMemberDto.Name,
            Email = createMemberDto.Email,
            PhoneNumber = createMemberDto.PhoneNumber,
            DateOfBirth = createMemberDto.DateOfBirth,
            Password = createMemberDto.Password

        };
        members.Add(newMember);
        return newMember;
    }

    public Member? UpdateMemberInfo(int id , UpdateMemberDto updateMemberDto)
    {
        var ExistingMember = members.FirstOrDefault(m => m.Id ==id);
        if(ExistingMember == null)
        {
            return null;
        }
        var updatedMember = new Member
        {
            Id = ExistingMember.Id,
            Name = updateMemberDto.Name,
            Email = updateMemberDto.Email,
            PhoneNumber = updateMemberDto.PhoneNumber,
            Password = updateMemberDto.Password,
            DateOfBirth = ExistingMember.DateOfBirth,
            Status = ExistingMember.Status
        };
      
        return updatedMember;
    }

    public void DeleteMember(int id)
    {
        var DeativateMember = members.FirstOrDefault(m => m.Id == id);
        if(DeativateMember != null)
        {
            DeativateMember.Status = false;
        }
    }
}