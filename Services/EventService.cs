using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Provides event data. Shared across Events and Register pages.
/// </summary>
public class EventService
{
    private readonly List<EventModel> _events = new();

    public IReadOnlyList<EventModel> GetEvents()
    {
        if (_events.Count == 0)
        {
            _events.AddRange(new[]
            {
                new EventModel
                {
                    Id = 1,
                    Name = "Tech Conference 2025",
                    Date = new DateTime(2025, 3, 15, 9, 0, 0),
                    Location = "Convention Center, Downtown",
                    Description = "A full-day conference featuring the latest in software development, AI, and cloud technologies. Network with industry experts.",
                    RegisteredCount = 0
                },
                new EventModel
                {
                    Id = 2,
                    Name = "Blazor Workshop",
                    Date = new DateTime(2025, 3, 22, 14, 0, 0),
                    Location = "Microsoft Office, Building 3",
                    Description = "Hands-on workshop to build modern web apps with Blazor WebAssembly. Perfect for .NET developers.",
                    RegisteredCount = 0
                },
                new EventModel
                {
                    Id = 3,
                    Name = "Community Meetup",
                    Date = new DateTime(2025, 4, 5, 18, 30, 0),
                    Location = "The Hub Cafe",
                    Description = "Casual meetup for local developers. Share ideas, get feedback, and make connections.",
                    RegisteredCount = 0
                }
            });
        }
        return _events.AsReadOnly();
    }

    public EventModel? GetById(int id) => _events.FirstOrDefault(e => e.Id == id);
}
