using EventEaseApp.Models;

namespace EventEaseApp.Services;

public interface IAttendanceService
{
    Task InitializeAsync();
    Task<AttendanceRecord?> RegisterAsync(Guid eventId, string fullName, string email, int seats);
    IReadOnlyList<AttendanceRecord> GetByEvent(Guid eventId);
    int GetTotalSeats(Guid eventId);
}
