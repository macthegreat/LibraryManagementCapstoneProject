using Library.Api.Models;
using Library.Api.DTOs.MemberDto;
using Microsoft.AspNetCore.Mvc;
using Library.Api.Services.MemberServices;
using Library.Api.DTOs.Query;

[ApiController]
[Route("api/v1/[controller]")]

public class MemberController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet()]
    public IActionResult GetAllMembers([FromQuery] MemberQuery query)
    {
        var allMembers = _memberService.GetAllMembers(query);
        return Ok(allMembers);
    }

    [HttpGet("{id}")]
    public IActionResult GetMemberById(int id)
    {
        var member = _memberService.GetMemberById(id);
        if(member == null)
        {
            return NotFound();
        }
        return Ok(member);
    }

    [HttpPost()]
    public IActionResult CreateNewmember(CreateMemberDto createMemberDto)
    {
        var newMember =_memberService.CreateNewMember(createMemberDto);
        return CreatedAtAction(nameof(GetMemberById), new{id = newMember.Id}, newMember);
    } 

    [HttpPut("{id}")]
    public IActionResult UpdateMember(int id, UpdateMemberDto updateMemberDto)
    {
        var updatedMember = _memberService.UpdateMemberInfo(id,updateMemberDto);

        if(updatedMember == null)
        {
            return NotFound();
        }
        return Ok(updatedMember);
    }

    [HttpDelete("{id}")]
    public IActionResult Deletemember(int id)
    {
        var member = _memberService.GetMemberById(id);

        if(member == null)
        {
            return NotFound();
        }
        _memberService.DeleteMember(id);
        return NoContent();
    }
}
