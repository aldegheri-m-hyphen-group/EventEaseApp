namespace EventEaseApp.Services;

// Stato della sessione utente condiviso tra i componenti finché la scheda del browser resta aperta.
public class UserSessionService : IUserSessionService
{
    private readonly HashSet<Guid> _registeredEventIds = new();

    public string? CurrentFullName { get; private set; }
    public string? CurrentEmail { get; private set; }
    public IReadOnlyCollection<Guid> RegisteredEventIds => _registeredEventIds;

    public event Action? OnChange;

    public void SetCurrentUser(string fullName, string email)
    {
        CurrentFullName = fullName;
        CurrentEmail = email;
        OnChange?.Invoke();
    }

    public void MarkRegistered(Guid eventId)
    {
        _registeredEventIds.Add(eventId);
        OnChange?.Invoke();
    }

    public bool IsRegisteredFor(Guid eventId) => _registeredEventIds.Contains(eventId);
}
