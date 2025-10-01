namespace chatApp.Domain.Entities;

public class Message : BaseAuditableEntity
{
    public string? User { get; set; }
    public string? Text { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
