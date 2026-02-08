namespace EventEase.Models;

/// <summary>
/// Represents a user registration for an event.
/// </summary>
public class RegistrationModel
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
}
