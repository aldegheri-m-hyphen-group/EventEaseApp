# 02 — Modello dati e persistenza JSON

[← Torna alla roadmap](./00-roadmap.md)

Questo documento formalizza il modello dati emerso dalle [02-Activity1.md](./02-Activity1.md), [03-Activity2.md](./03-Activity2.md) e [04-Activity3.md](./04-Activity3.md) (finora gestito solo in memoria) e definisce la strategia per renderlo persistente in locale, in formato JSON, come richiesto dai requisiti (RF06, RNF01, RNF02).

## 1. Obiettivo della fase

- Far sopravvivere eventi e presenze alla chiusura del browser, senza database né API.
- Completare le funzionalità di creazione/modifica/eliminazione evento (RF02-RF04), attualmente non implementate perché mancava un meccanismo di salvataggio permanente.
- Mantenere l'app semplice: nessuna dipendenza esterna oltre a quanto già presente nel progetto.

## 2. Modello dati formalizzato

### 2.1 Evento (`Event`)

| Campo | Tipo | Obbligatorio | Note |
|-------|------|--------------|------|
| Id | Guid | Sì | Generato automaticamente dall'app |
| Title | string | Sì | Titolo dell'evento |
| Date | DateTime | Sì | Data dell'evento |
| Time | TimeSpan? | No | Ora di inizio |
| Location | string? | No | Luogo dell'evento |
| Description | string? | No | Note aggiuntive |

`IsInterested` (già presente nella classe `Event` per il two-way binding della [EventCard](../Shared/EventCard.razor)) resta uno **stato di interfaccia** e non viene persistito: è specifico della sessione di navigazione corrente.

### 2.2 Presenza (`AttendanceRecord`)

| Campo | Tipo | Obbligatorio | Note |
|-------|------|--------------|------|
| Id | Guid | Sì | Generato automaticamente |
| EventId | Guid | Sì | Riferimento all'evento |
| FullName | string | Sì | Nome e cognome del partecipante |
| Email | string | Sì | Email del partecipante |
| Seats | int | Sì | Numero di posti (1-20) |
| RegisteredAt | DateTime | Sì | Timestamp della registrazione |

I dati inseriti nel modulo di registrazione (`EventRegistrationInfo`) restano un modello **di solo input del form**: alla conferma vengono trasformati in un `AttendanceRecord` da persistere. Non è necessario salvare separatamente le registrazioni "in corso di compilazione".

### 2.3 Stato di sessione (`UserSessionService`)

Rimane **non persistito**: nome/email correnti ed elenco eventi a cui si è registrati servono solo a precompilare i form e mostrare il banner nella sessione attiva, come da requisito RF16. Alla chiusura della scheda del browser si azzera.

## 3. Strategia di persistenza

### 3.1 Opzioni valutate

| Opzione | Vantaggi | Svantaggi | Adatta per v1? |
|---------|----------|-----------|-----------------|
| `localStorage` (via JS interop) | Supportata da tutti i browser, nessuna interazione richiesta all'utente, semplice da implementare | Limite di ~5 MB, dati legati al browser/profilo, non è un "file" visibile all'utente | ✅ Sì |
| `IndexedDB` (via JS interop) | Capienza maggiore, adatta a molti record | API più complessa da wrappare, over-engineering per i volumi di EventEaseApp | ⏳ Valutabile in futuro se i volumi crescono |
| File System Access API (salvataggio su un file `.json` reale) | Il file è realmente visibile/spostabile sul computer dell'utente | Supportata solo da browser Chromium, richiede un gesto utente per selezionare il file ad ogni sessione, non adatta a un salvataggio automatico e trasparente | ⏳ Rimandata: proposta come funzionalità avanzata di export/import (vedi [05-funzionalita-avanzate.md](./05-funzionalita-avanzate.md)) |

### 3.2 Decisione

Per la v1 si adotta **`localStorage`**, con i dati serializzati in **JSON** tramite `System.Text.Json`: soddisfa il requisito "dati salvati in formato JSON sul dispositivo dell'utente" restando semplice, automatico e compatibile con qualunque browser. L'esportazione/importazione di un vero file `.json` (tramite File System Access API o download/upload) resta un'evoluzione futura facoltativa, senza impatto sull'architettura scelta ora.

### 3.3 Struttura del dato persistito

Un'unica chiave di `localStorage` (`eventease.data.v1`) contiene un oggetto JSON con due collezioni:

```json
{
  "events": [
    { "id": "...", "title": "...", "date": "2026-09-01T00:00:00", "time": "09:30:00", "location": "...", "description": "..." }
  ],
  "attendances": [
    { "id": "...", "eventId": "...", "fullName": "...", "email": "...", "seats": 2, "registeredAt": "2026-08-25T10:00:00" }
  ]
}
```

Il suffisso `.v1` nella chiave consente in futuro di introdurre una nuova versione dello schema senza rompere i dati già salvati dagli utenti.

## 4. Impatto sui servizi esistenti

Le interfacce `IEventService` e `IAttendanceService` restano concettualmente le stesse viste dai componenti, con due aggiunte necessarie per la persistenza:

- Un metodo di inizializzazione asincrono (`InitializeAsync`), che carica i dati da `localStorage` in una cache in memoria **una sola volta**, all'avvio dell'app.
- Metodi di scrittura asincroni (`AddAsync`, `UpdateAsync`, `DeleteAsync`, `RegisterAsync`), che aggiornano la cache e salvano subito il JSON aggiornato.

Le letture (`GetEvents`, `GetById`, `GetByEvent`, `GetTotalSeats`) restano **sincrone**, leggendo dalla cache in memoria: i componenti esistenti non cambiano logica, cambia solo la sorgente dei dati.

```text
IEventService
 ├─ Task InitializeAsync()
 ├─ IReadOnlyList<Event> GetEvents()          (sync, da cache)
 ├─ Event? GetById(Guid id)                    (sync, da cache)
 ├─ Task AddAsync(Event ev)
 ├─ Task UpdateAsync(Event ev)
 └─ Task DeleteAsync(Guid id)

IAttendanceService
 ├─ Task InitializeAsync()
 ├─ IReadOnlyList<AttendanceRecord> GetByEvent(Guid eventId)   (sync, da cache)
 ├─ int GetTotalSeats(Guid eventId)                             (sync, da cache)
 └─ Task<AttendanceRecord> RegisterAsync(Guid eventId, string fullName, string email, int seats)
```

Una nuova interfaccia di infrastruttura, `IJsonLocalStorageService`, incapsula la lettura/scrittura JSON su `localStorage` tramite `IJSRuntime`, così che `EventService` e `AttendanceService` non conoscano i dettagli dell'interop JS (componenti disaccoppiati, RNF05):

```text
IJsonLocalStorageService
 ├─ Task<T?> ReadAsync<T>(string key)
 └─ Task WriteAsync<T>(string key, T value)
```

## 5. Ciclo di vita dei dati

1. All'avvio dell'app, prima di mostrare le pagine, viene chiamato `InitializeAsync()` su `IEventService` e `IAttendanceService` (es. da `App.razor`), mostrando un semplice indicatore di caricamento nel frattempo.
2. Se `localStorage` non contiene ancora dati (primo avvio), i servizi inizializzano la cache con gli eventi di esempio attuali, così l'app resta subito utilizzabile.
3. Ogni operazione di scrittura (creazione/modifica/eliminazione evento, nuova registrazione) aggiorna la cache in memoria e riscrive subito la chiave `localStorage` corrispondente.
4. Se il JSON salvato risulta illeggibile o corrotto, il servizio lo ignora, riparte da una cache vuota/di esempio e segnala l'anomalia in console, senza bloccare l'app.

## 6. Domande aperte risolte

- ✅ Meccanismo di persistenza: `localStorage` + JSON, deciso al punto 3.2 (chiude la domanda aperta lasciata in [01-requisiti.md](./01-requisiti.md)).

## 7. Prossimi passi

1. Implementare `IJsonLocalStorageService` e il relativo modulo JS di interop.
2. Aggiornare `EventService` e `AttendanceService` con inizializzazione asincrona, cache in memoria e metodi di scrittura persistenti.
3. Implementare le pagine/form mancanti per creazione e modifica evento (RF02-RF03) ed eliminazione (RF04).
4. Aggiornare [03-architettura.md](./03-architettura.md) con la posizione dei nuovi servizi/componenti nell'architettura complessiva.

---

[← Torna alla roadmap](./00-roadmap.md)
