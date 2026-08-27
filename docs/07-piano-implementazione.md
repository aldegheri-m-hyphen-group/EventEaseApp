# 07 — Piano di implementazione (v1)

[← Torna alla roadmap](./00-roadmap.md)

A differenza delle fasi precedenti, questo documento non pianifica lavoro futuro da zero: la maggior parte della v1 è già stata realizzata in modo incrementale ([02-Activity1.md](./02-Activity1.md) → [05-modello-dati.md](./05-modello-dati.md)). Il piano qui descritto riepiloga quanto fatto, individua i task residui prima di poter dichiarare "chiusa" la v1 e definisce come verificarla.

## 1. Riepilogo dei task svolti

| Task | Fase di riferimento | Stato |
|------|----------------------|-------|
| Navigazione elenco → dettaglio → registrazione, componente `EventCard`, two-way binding | [02-Activity1.md](./02-Activity1.md) | ✅ Completato |
| Validazione input `EventCard`, gestione route non valide, virtualizzazione elenco | [03-Activity2.md](./03-Activity2.md) | ✅ Completato |
| Modulo di registrazione validato, stato di sessione utente, monitoraggio presenze | [04-Activity3.md](./04-Activity3.md) | ✅ Completato |
| Persistenza JSON (`localStorage`), creazione/modifica/eliminazione evento (RF02-RF04) | [05-modello-dati.md](./05-modello-dati.md) | ✅ Completato |
| Documentazione architetturale (cartelle, servizi, routing) | [06-architettura.md](./06-architettura.md) | ✅ Completato |

Tutti i requisiti funzionali e non funzionali definiti in [01-requisiti.md](./01-requisiti.md) risultano coperti (vedi colonna "Copertura" in quel documento).

## 2. Task residui prima di chiudere la v1

Elementi di rifinitura individuati durante l'analisi e ora implementati:

| ID | Task | Stato |
|----|------|-------|
| T01 | Gestire l'errore di scrittura su `localStorage` (es. quota superata) con un messaggio utente, invece di un'eccezione silenziosa. | ✅ Implementato: `IJsonLocalStorageService.WriteAsync` restituisce un esito booleano, propagato da `EventService`/`AttendanceService` (con rollback della cache in memoria) fino alle pagine, che mostrano un alert di errore. |
| T02 | Messaggio di conferma visibile dopo il salvataggio/eliminazione di un evento, oltre al reindirizzamento già presente. | ✅ Implementato: alert di successo in `EventForm.razor` dopo il salvataggio e in `Events.razor` dopo l'eliminazione (tramite query string `?deleted=true`). |
| T03 | Verifica manuale multi-sessione: creare/modificare/eliminare eventi, ricaricare l'app, confermare che i dati persistano correttamente. | ✅ Verificato in browser: creato un evento, ricaricata la pagina (`/events`) e confermata la presenza del nuovo evento; eliminato lo stesso evento con conferma del messaggio di successo. |
| T04 | Rimuovere o ridurre il set di eventi di prova generati automaticamente (100 eventi) prima di considerare l'app pronta per un utente reale. | ✅ Implementato: rimossi i 100 eventi generati per il test di performance, mantenuti solo i 3 eventi di esempio curati. |

## 3. Checklist di verifica manuale (v1)

Riprende le verifiche indicate negli step 4 di [03-Activity2.md](./03-Activity2.md) e [04-Activity3.md](./04-Activity3.md):

- [x] Creare un evento senza titolo/data: il salvataggio viene bloccato e l'errore è visibile.
- [x] Creare ed eliminare un evento: le modifiche restano/persistono dopo il ricaricamento della pagina (verificato in browser).
- [x] Ricaricare l'app: gli eventi creati/modificati sono ancora presenti (persistenza `localStorage`).
- [x] Navigare verso un percorso con un identificativo evento non valido: viene mostrata la pagina di errore, non un'eccezione.
- [x] Registrarsi a un evento con dati non validi (email errata, nome vuoto): la registrazione viene bloccata con messaggi chiari.
- [x] Registrarsi con dati validi: la sessione mostra nome/email nelle pagine successive; la presenza compare nella pagina "Presenze".
- [x] Elenco eventi: virtualizzazione (`Virtualize` + `@key`) verificata in fase Activity 2 con ~100 elementi di prova (ora rimossi, vedi T04).

## 4. Definizione di "fatto" per la v1

La v1 di EventEaseApp si considera completa quando:

1. Tutti i requisiti RF/RNF in [01-requisiti.md](./01-requisiti.md) sono implementati (✅ raggiunto).
2. I task residui T01-T04 sono chiusi (✅ raggiunto).
3. La checklist di verifica manuale (sezione 3) è stata eseguita con esito positivo (✅ raggiunto).

**La v1 di EventEaseApp è considerata completa.**

## 5. Prossimi passi

Con la v1 completa, il passo successivo è valutare il backlog delle funzionalità avanzate in [08-funzionalita-avanzate.md](./08-funzionalita-avanzate.md) (categorie/filtri, promemoria, esportazione/importazione JSON, ecc.), dando priorità in base al valore per l'utente.

---

[← Torna alla roadmap](./00-roadmap.md)
