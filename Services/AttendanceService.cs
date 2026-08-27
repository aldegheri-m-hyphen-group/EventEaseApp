using EventEaseApp.Models;

namespace EventEaseApp.Services;

// Presenze persistite in localStorage (JSON).
public class AttendanceService : IAttendanceService
{
    private const string StorageKey = "eventease.attendances.v1";

    private readonly IJsonLocalStorageService _storage;
    private List<AttendanceRecord> _attendances = new();
    private bool _isInitialized;

    public AttendanceService(IJsonLocalStorageService storage)
    {
        _storage = storage;
    }

    public async Task InitializeAsync()
    {
        if (_isInitialized)
        {
            return;
        }

        _attendances = await _storage.ReadAsync<List<AttendanceRecord>>(StorageKey) ?? new List<AttendanceRecord>();
        _isInitialized = true;
    }

    public async Task<AttendanceRecord?> RegisterAsync(Guid eventId, string fullName, string email, int seats)
    {
        var record = new AttendanceRecord
        {
            EventId = eventId,
            FullName = fullName,
            Email = email,
            Seats = seats
        };

        _attendances.Add(record);
        var saved = await _storage.WriteAsync(StorageKey, _attendances);

        if (!saved)
        {
            _attendances.Remove(record);
            return null;
        }

        return record;
    }

    public IReadOnlyList<AttendanceRecord> GetByEvent(Guid eventId) =>
        _attendances.Where(a => a.EventId == eventId).OrderByDescending(a => a.RegisteredAt).ToList();

    public int GetTotalSeats(Guid eventId) =>
        _attendances.Where(a => a.EventId == eventId).Sum(a => a.Seats);
}
