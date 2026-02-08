namespace EventEase.Models;

/// <summary>
/// Represents an event in the EventEase application.
/// </summary>
public class EventModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int RegisteredCount { get; set; }
}
