# 06 — Architettura componenti Blazor

[← Torna alla roadmap](./00-roadmap.md)

Questo documento fotografa l'architettura **effettivamente realizzata** in [02-Activity1.md](./02-Activity1.md), [03-Activity2.md](./03-Activity2.md), [04-Activity3.md](./04-Activity3.md) e [05-modello-dati.md](./05-modello-dati.md), organizzandola in modo da poterla usare come riferimento per le fasi successive (piano di implementazione, nuove funzionalità).

## 1. Struttura delle cartelle

```text
EventEaseApp/
├─ Models/       → entità di dominio (POCO, senza logica)
├─ Services/      → logica applicativa, accesso ai dati, stato condiviso
├─ Shared/        → componenti UI riutilizzabili e disaccoppiati
├─ Pages/         → pagine instradabili (una responsabilità per route)
├─ Layout/        → layout dell'app e menu di navigazione
└─ wwwroot/       → asset statici (Bootstrap 5, Font Awesome, CSS)
```

Questa separazione soddisfa il requisito RNF05 (componenti disaccoppiati): le pagine non conoscono i dettagli di persistenza (JS interop, `localStorage`), ma dipendono solo dalle interfacce dei servizi.

## 2. Modelli (`Models/`)

| Classe | Ruolo |
|--------|-------|
| `Event.cs` | Evento (Titolo, Data, Ora, Luogo, Descrizione, Id) con validazione tramite `DataAnnotations`. |
| `EventRegistration.cs` (`EventRegistrationInfo`) | Dati del form di registrazione a un evento (nome, email, posti), con validazione. |
| `AttendanceRecord.cs` | Presenza confermata: copia dei dati di registrazione + riferimento all'evento e timestamp. |

## 3. Servizi (`Services/`)

| Interfaccia | Implementazione | Responsabilità | Lifetime DI |
|-------------|------------------|-----------------|-------------|
| `IJsonLocalStorageService` | `JsonLocalStorageService` | Interop con `localStorage` del browser; serializza/deserializza JSON. Unico punto che conosce `IJSRuntime`. | Scoped |
| `IEventService` | `EventService` | Cache in memoria degli eventi, caricata da `IJsonLocalStorageService` (`InitializeAsync`); espone letture sincrone e scritture asincrone (CRUD). | Scoped |
| `IAttendanceService` | `AttendanceService` | Cache delle presenze, stessa logica di inizializzazione/persistenza di `IEventService`. | Scoped |
| `IUserSessionService` | `UserSessionService` | Stato di sessione **non persistito** (utente corrente, eventi a cui ci si è registrati), con evento `OnChange` per notificare i componenti sottoscritti. | Scoped |

Tutti i servizi sono registrati in [Program.cs](../Program.cs) dietro la loro interfaccia: le pagine dipendono solo dalle interfacce (`@inject IEventService ...`), mai dalle classi concrete.

### 3.1 Flusso dei dati

```mermaid
flowchart LR
    Page[Pagine .razor] -->|chiamano| Svc[IEventService / IAttendanceService]
    Svc -->|InitializeAsync / Save| Storage[IJsonLocalStorageService]
    Storage -->|IJSRuntime interop| LS[(localStorage del browser)]
```

- All'avvio, [App.razor](../App.razor) invoca `InitializeAsync()` su `IEventService` e `IAttendanceService` prima di mostrare il `Router` (mostrando uno spinner nel frattempo).
- Le pagine leggono da cache in memoria in modo sincrono; ogni scrittura (create/update/delete/registrazione) è asincrona e persiste subito su `localStorage`.

### 3.2 Stato di sessione condiviso

```mermaid
sequenceDiagram
    participant Reg as EventRegistration.razor
    participant Sess as IUserSessionService
    participant Layout as MainLayout.razor
    Reg->>Sess: SetCurrentUser(nome, email) / MarkRegistered(eventId)
    Sess-->>Layout: OnChange (evento)
    Layout->>Layout: StateHasChanged (banner sessione aggiornato)
```

`MainLayout.razor` si sottoscrive a `OnChange` in `OnInitialized` e si disiscrive in `Dispose` (`@implements IDisposable`), evitando memory leak tipici dei Blazor state container.

## 4. Componenti condivisi (`Shared/`)

| Componente | Ruolo |
|------------|-------|
| `EventCard.razor` | Presenta i dati di sintesi di un evento; valida i dati ricevuti (`OnParametersSet`) e disabilita l'interazione se non validi; espone un binding a due vie (`IsInterested` + `IsInterestedChanged`) senza conoscere da dove arrivano i dati (usato sia nell'elenco eventi che, potenzialmente, altrove). |

## 5. Pagine e routing (`Pages/`)

| Pagina | Route | Scopo |
|--------|-------|-------|
| `Home.razor` | `/` | Pagina iniziale generata dal template. |
| `Events.razor` | `/events` | Elenco eventi (virtualizzato), link a "Nuovo evento". |
| `EventDetails.razor` | `/events/{EventId:guid}` | Dettaglio evento, azioni Registrati / Vedi presenze / Modifica / Elimina. |
| `EventForm.razor` | `/events/nuovo`, `/events/{EventId:guid}/modifica` | Creazione e modifica evento (stesso componente, validato). |
| `EventRegistration.razor` | `/events/{EventId:guid}/registrazione` | Form di registrazione a un evento, validato, aggiorna sessione e presenze. |
| `EventAttendance.razor` | `/events/{EventId:guid}/presenze` | Consultazione delle presenze registrate per un evento. |
| `NotFound.razor` | `/not-found` | Pagina di errore per percorsi inesistenti o malformati (route non risolte da `App.razor`). |

```mermaid
flowchart LR
    Events["/events<br/>Elenco eventi"] -->|Dettagli| Details["/events/{id}<br/>Dettaglio"]
    Events -->|Nuovo evento| Form["/events/nuovo<br/>Crea evento"]
    Details -->|Modifica| FormEdit["/events/{id}/modifica<br/>Modifica evento"]
    Details -->|Registrati| Reg["/events/{id}/registrazione<br/>Registrazione"]
    Details -->|Vedi presenze| Att["/events/{id}/presenze<br/>Presenze"]
    Reg -->|Torna ai dettagli| Details
    Details -->|Elimina| Events
```

Tutte le route che accettano un identificativo usano il vincolo `{EventId:guid}`: un percorso con un identificativo non valido non viene risolto da nessuna route e ricade sulla pagina `NotFound` (RF13).

## 6. Convenzioni adottate

- **UI**: Bootstrap 5 (card, form, alert, tabelle) e icone Font Awesome 6 (RNF03, RNF04).
- **Validazione**: `DataAnnotations` + `EditForm`/`DataAnnotationsValidator`/`ValidationMessage` per tutti i form (evento, registrazione).
- **Performance liste**: componente `Virtualize` + `@key` per l'elenco eventi (RF14).
- **Gestione errori di routing**: vincoli di route (`:guid`) + `NotFoundPage` in `App.razor` (RF13, RNF07).
- **Persistenza**: unico punto di accesso a `localStorage` tramite `IJsonLocalStorageService`, mai chiamato direttamente dalle pagine.

## 7. Prossimi passi

1. Pianificare in [07-piano-implementazione.md](./07-piano-implementazione.md) i task residui (se emersi) e le eventuali rifiniture di UX.
2. Valutare le funzionalità avanzate del backlog ([08-funzionalita-avanzate.md](./08-funzionalita-avanzate.md)), es. esportazione/importazione del file JSON, categorie/filtri, promemoria.

---

[← Torna alla roadmap](./00-roadmap.md)
