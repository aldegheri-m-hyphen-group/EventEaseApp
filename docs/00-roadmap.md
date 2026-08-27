# EventEaseApp — Roadmap di sviluppo

Questo documento è il punto di ingresso della documentazione di analisi e progettazione di **EventEaseApp**, un'applicazione Blazor WebAssembly per la gestione semplificata di eventi, con persistenza dei dati esclusivamente locale (file JSON sul dispositivo dell'utente, nessun database o API esterna).

L'approccio è incrementale: si parte da una versione molto semplice (MVP) e si aggiungono via via funzionalità più avanzate. Ogni fase del progetto è documentata in un file separato, collegato da questa roadmap.

## Stato di avanzamento

| Fase | Documento | Stato |
|------|-----------|-------|
| 1. Requisiti | [01-requisiti.md](./01-requisiti.md) | ✅ Bozza v1 completata |
| Activity 1 — Navigazione e dettaglio evento | [02-Activity1.md](./02-Activity1.md) | ✅ Implementata |
| Activity 2 — Validazione, routing e performance | [03-Activity2.md](./03-Activity2.md) | ✅ Implementata |
| Activity 3 — Registrazione, stato e presenze | [04-Activity3.md](./04-Activity3.md) | ✅ Implementata |
| 2. Modello dati e persistenza JSON | [05-modello-dati.md](./05-modello-dati.md) | ✅ Analisi e implementazione completate |
| 3. Architettura componenti Blazor | [06-architettura.md](./06-architettura.md) | ✅ Analisi completata |
| 4. Piano di implementazione (task) | [07-piano-implementazione.md](./07-piano-implementazione.md) | ✅ v1 completata |
| 5. Funzionalità avanzate (backlog futuro) | 08-funzionalita-avanzate.md | ⏳ Da definire |

> Man mano che si procede con l'analisi, i documenti "Da definire" verranno creati e il link in questa tabella diventerà attivo.

> **Perché il modello dati viene dopo le Activity 1-3?** Le Activity hanno già introdotto, tramite implementazione diretta, un modello dati funzionante in memoria (`Event`, `EventRegistrationInfo`, `AttendanceRecord`) dietro le interfacce `IEventService`/`IAttendanceService`/`IUserSessionService`. La fase 2 formalizza questi modelli e vi aggiunge la persistenza JSON locale (oltre alle funzionalità di creazione/modifica/eliminazione evento ancora mancanti), senza dover ridisegnare quanto già costruito e validato con l'utente.

## Principi guida del progetto

- **Semplicità prima di tutto**: la versione 1 (MVP) copre solo le funzionalità essenziali di gestione eventi (CRUD).
- **Nessun backend**: nessun database, nessuna API remota. I dati vivono esclusivamente sul dispositivo dell'utente in formato JSON.
- **Incrementale**: le funzionalità avanzate (categorie, promemoria, ricerca/filtri, condivisione, ecc.) verranno aggiunte in fasi successive, documentate separatamente.
- **Stack tecnico**: Blazor WebAssembly (.NET), Bootstrap 5 per la UI, Font Awesome 6 Pro per le icone, componenti disaccoppiati.

## Prossimi passi

1. Validare i requisiti dell'MVP ([01-requisiti.md](./01-requisiti.md)).
2. Definire il modello dati, la persistenza JSON locale e completare creazione/modifica/eliminazione evento (RF02-RF04).
3. Definire l'architettura dei componenti Blazor (pagine, componenti condivisi, servizi).
4. Pianificare i task di implementazione dell'MVP.
