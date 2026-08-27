using System.ComponentModel.DataAnnotations;

namespace EventEaseApp.Models;

public class Event
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Il titolo è obbligatorio.")]
    [StringLength(150, ErrorMessage = "Il titolo non può superare i 150 caratteri.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "La data è obbligatoria.")]
    public DateTime Date { get; set; } = DateTime.Today;

    public TimeSpan? Time { get; set; }
    public string? Location { get; set; }
    public string? Description { get; set; }
    public bool IsInterested { get; set; }
}
