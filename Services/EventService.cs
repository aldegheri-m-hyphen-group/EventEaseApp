using EventEaseApp.Models;

namespace EventEaseApp.Services;

// Eventi persistiti in localStorage (JSON); al primo avvio viene creato un set di esempio.
public class EventService : IEventService
{
    private const string StorageKey = "eventease.events.v1";

    private readonly IJsonLocalStorageService _storage;
    private List<Event> _events = new();
    private bool _isInitialized;

    public EventService(IJsonLocalStorageService storage)
    {
        _storage = storage;
    }

    public async Task InitializeAsync()
    {
        if (_isInitialized)
        {
            return;
        }

        var stored = await _storage.ReadAsync<List<Event>>(StorageKey);

        if (stored is null)
        {
            _events = BuildSampleEvents();
            await SaveAsync();
        }
        else
        {
            _events = stored;
        }

        _isInitialized = true;
    }

    public IReadOnlyList<Event> GetEvents() => _events;

    public Event? GetById(Guid id) => _events.FirstOrDefault(e => e.Id == id);

    public async Task<bool> AddAsync(Event ev)
    {
        _events.Add(ev);
        var saved = await SaveAsync();

        if (!saved)
        {
            _events.Remove(ev);
        }

        return saved;
    }

    public async Task<bool> UpdateAsync(Event ev)
    {
        var index = _events.FindIndex(e => e.Id == ev.Id);

        if (index < 0)
        {
            return false;
        }

        var previous = _events[index];
        _events[index] = ev;
        var saved = await SaveAsync();

        if (!saved)
        {
            _events[index] = previous;
        }

        return saved;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var index = _events.FindIndex(e => e.Id == id);

        if (index < 0)
        {
            return false;
        }

        var removed = _events[index];
        _events.RemoveAt(index);
        var saved = await SaveAsync();

        if (!saved)
        {
            _events.Insert(index, removed);
        }

        return saved;
    }

    private Task<bool> SaveAsync() => _storage.WriteAsync(StorageKey, _events);

    private static List<Event> BuildSampleEvents()
    {
        var events = new List<Event>
        {
            new Event
            {
                Title = "Conferenza Blazor 2026",
                Date = DateTime.Today.AddDays(10),
                Time = new TimeSpan(9, 30, 0),
                Location = "Milano - Centro Congressi",
                Description = "Una giornata dedicata alle novità di Blazor e .NET."
            },
            new Event
            {
                Title = "Festa di compleanno",
                Date = DateTime.Today.AddDays(3),
                Time = new TimeSpan(19, 0, 0),
                Location = "Casa di Marco",
                Description = "Festeggiamenti con amici e familiari."
            },
            new Event
            {
                Title = "Riunione di progetto",
                Date = DateTime.Today.AddDays(1),
                Time = new TimeSpan(15, 0, 0),
                Location = "Ufficio - Sala Riunioni 2",
                Description = "Allineamento sullo stato di avanzamento di EventEaseApp."
            }
        };

        return events;
    }
}
