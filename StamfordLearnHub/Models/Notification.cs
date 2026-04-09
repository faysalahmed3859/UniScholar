using System;

public class Notification
{
    public Guid Id { get; set; }
    public string UserId { get; set; } // Foreign key to AspNetUsers
    public string Title { get; set; }
    public string Message { get; set; }
    public DateTime DateCreated { get; set; }
    public bool IsRead { get; set; }
}
