using System.ComponentModel.DataAnnotations;

namespace EventEaseApp.Models;

// Nome distinto dalla pagina Pages.EventRegistration per evitare ambiguità di risoluzione del tipo.
public class EventRegistrationInfo
{
    public Guid EventId { get; set; }

    [Required(ErrorMessage = "Il nome e cognome è obbligatorio.")]
    [StringLength(100, ErrorMessage = "Il nome non può superare i 100 caratteri.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email è obbligatoria.")]
    [EmailAddress(ErrorMessage = "Inserisci un indirizzo email valido.")]
    public string Email { get; set; } = string.Empty;

    [Range(1, 20, ErrorMessage = "Il numero di posti deve essere compreso tra 1 e 20.")]
    public int Seats { get; set; } = 1;
}
