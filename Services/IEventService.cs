using EventEaseApp.Models;

namespace EventEaseApp.Services;

public interface IEventService
{
    Task InitializeAsync();
    IReadOnlyList<Event> GetEvents();
    Event? GetById(Guid id);
    Task<bool> AddAsync(Event ev);
    Task<bool> UpdateAsync(Event ev);
    Task<bool> DeleteAsync(Guid id);
}
