using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Manages application-wide state including user session and registrations.
/// Implements simple state management for the EventEase application.
/// </summary>
public class AppStateService
{
    // Track if user has completed registration (simple session state)
    public bool IsRegistered { get; private set; }
    public string? RegisteredUserName { get; private set; }
    public string? RegisteredUserEmail { get; private set; }

    // Store all registrations for attendance tracking
    private readonly List<RegistrationModel> _registrations = new();
    public IReadOnlyList<RegistrationModel> Registrations => _registrations.AsReadOnly();

    /// <summary>
    /// Event raised when state changes - enables components to react and re-render.
    /// </summary>
    public event Action? OnChange;

    /// <summary>
    /// Registers a user for an event and updates attendance count.
    /// </summary>
    public void RegisterForEvent(int eventId, string fullName, string email)
    {
        var registration = new RegistrationModel
        {
            Id = _registrations.Count + 1,
            EventId = eventId,
            FullName = fullName,
            Email = email,
            RegisteredAt = DateTime.UtcNow
        };

        _registrations.Add(registration);
        IsRegistered = true;
        RegisteredUserName = fullName;
        RegisteredUserEmail = email;

        NotifyStateChanged();
    }

    /// <summary>
    /// Gets the number of registrations for a specific event.
    /// </summary>
    public int GetRegistrationCountForEvent(int eventId)
    {
        return _registrations.Count(r => r.EventId == eventId);
    }

    /// <summary>
    /// Clears the registration session state.
    /// </summary>
    public void ClearSession()
    {
        IsRegistered = false;
        RegisteredUserName = null;
        RegisteredUserEmail = null;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
