namespace EventEaseApp.Services;

public interface IUserSessionService
{
    string? CurrentFullName { get; }
    string? CurrentEmail { get; }
    IReadOnlyCollection<Guid> RegisteredEventIds { get; }

    event Action? OnChange;

    void SetCurrentUser(string fullName, string email);
    void MarkRegistered(Guid eventId);
    bool IsRegisteredFor(Guid eventId);
}
