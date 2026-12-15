namespace Library.Api.Models;
using Library.Api.Enums;

public class Notification
{
    public Guid Id {get;set;} = Guid.NewGuid();
    public Guid UserId{get;set;} = Guid.NewGuid();
    public string Title{get;set;}
    public string Message{get;set;}
    public NotificationType Type{get;set;}
    public bool IsRead {get;set;}
    public DateTime CreatedAtUtc {get;set;}
}
