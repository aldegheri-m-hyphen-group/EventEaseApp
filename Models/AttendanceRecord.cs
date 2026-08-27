namespace EventEaseApp.Models;

public class AttendanceRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Seats { get; set; } = 1;
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
}
