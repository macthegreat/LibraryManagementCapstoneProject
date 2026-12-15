namespace Library.Api.Models;

public class Loan
{
    public int Id {get;set;}=Guid.NewGuid().ToString("N").Substring(1,4);
    public string BookId{get;set;}=Guid.NewGuid().ToString("N").Substring(1,4);
    public string MemberId{get;set;}=Guid.NewGuid().ToString("N").Substring(1,4);
    public DateTime IssuedAt{get;set;}=DateTime.UtcNow;
    public DateTime DueAt{get;set;}
    public DateTime ReturnedAtUtc {get;set;}
}