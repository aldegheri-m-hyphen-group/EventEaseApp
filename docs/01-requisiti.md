# 01 — Requisiti (MVP v1)

[← Torna alla roadmap](./00-roadmap.md)

## 1. Obiettivo

Realizzare una applicazione **Blazor WebAssembly** per la gestione semplificata di eventi personali (es. appuntamenti, feste, riunioni, scadenze), pensata per un singolo utente, senza backend: tutti i dati sono salvati **localmente sul dispositivo dell'utente in formato JSON**.

La versione 1 (v1) comprende, oltre alla gestione di base degli eventi, anche la navigazione tra le pagine, la registrazione dei partecipanti con relativa validazione, il tracciamento della sessione utente e il monitoraggio delle presenze: funzionalità realizzate progressivamente in [02-Activity1.md](./02-Activity1.md), [03-Activity2.md](./03-Activity2.md) e [04-Activity3.md](./04-Activity3.md). Le funzionalità avanzate restanti saranno aggiunte in fasi successive (vedi [08-funzionalita-avanzate.md](./08-funzionalita-avanzate.md)).

## 2. Requisiti funzionali (MVP v1)

### 2.1 Gestione eventi

| ID | Requisito | Descrizione | Copertura |
|----|-----------|--------------|-----------|
| RF01 | Elenco eventi | L'utente può visualizzare l'elenco di tutti gli eventi salvati, ordinati per data. | ✅ Activity 1 |
| RF02 | Creazione evento | L'utente può creare un nuovo evento compilando un form. | ✅ Fase 2 - modello dati |
| RF03 | Modifica evento | L'utente può modificare i dati di un evento esistente. | ✅ Fase 2 - modello dati |
| RF04 | Eliminazione evento | L'utente può eliminare un evento, previa conferma. | ✅ Fase 2 - modello dati |
| RF05 | Dettaglio evento | L'utente può visualizzare i dettagli completi di un singolo evento. | ✅ Activity 1 |
| RF06 | Persistenza locale | I dati degli eventi vengono salvati in formato JSON sul dispositivo dell'utente e ricaricati automaticamente all'avvio dell'app. | ✅ Fase 2 - modello dati |
| RF07 | Validazione dati minima | Titolo e data dell'evento sono obbligatori; non è permesso salvare un evento senza questi campi. | ✅ Fase 2 - modello dati |
| RF08 | Stato "nessun evento" | Se non ci sono eventi, l'app mostra un messaggio informativo invece di una lista vuota. | ✅ Activity 1 |

### 2.2 Navigazione e componenti (Activity 1)

| ID | Requisito | Descrizione | Copertura |
|----|-----------|--------------|-----------|
| RF09 | Navigazione tra pagine | L'utente può passare facilmente dall'elenco eventi ai dettagli e da questi al modulo di registrazione, tramite collegamenti di navigazione e route dedicate. | ✅ Activity 1 |
| RF10 | Componente Event Card | Le informazioni di sintesi di un evento sono presentate tramite un componente riutilizzabile e disaccoppiato (`EventCard`). | ✅ Activity 1 |
| RF11 | Aggiornamento dinamico dei dati | I dati dell'evento mostrati nella UI (es. stato "interessato") si aggiornano dinamicamente tramite data binding a due vie, senza ricaricare la pagina. | ✅ Activity 1 |

### 2.3 Robustezza e prestazioni (Activity 2)

| ID | Requisito | Descrizione | Copertura |
|----|-----------|--------------|-----------|
| RF12 | Validazione input Event Card | La Event Card valida i dati dell'evento ricevuti (titolo, data) e segnala/blocca l'interazione in caso di dati non validi. | ✅ Activity 2 |
| RF13 | Gestione percorsi non validi | Un percorso (URL) inesistente o malformato (es. identificativo evento non valido) mostra una pagina di errore dedicata invece di un'eccezione o schermata vuota. | ✅ Activity 2 |
| RF14 | Prestazioni elenco eventi | L'elenco eventi rimane fluido anche con un numero elevato di elementi, grazie a rendering ottimizzato (virtualizzazione delle liste). | ✅ Activity 2 |

### 2.4 Registrazione, sessione e presenze (Activity 3)

| ID | Requisito | Descrizione | Copertura |
|----|-----------|--------------|-----------|
| RF15 | Modulo di registrazione | L'utente può registrarsi a un evento tramite un form (nome, email, numero di posti) con validazione dei campi obbligatori e del formato email. | ✅ Activity 3 |
| RF16 | Tracciamento sessione utente | L'applicazione mantiene lo stato della sessione utente corrente (dati dell'ultima registrazione, eventi a cui ci si è registrati) condiviso tra le pagine finché la scheda del browser resta aperta. | ✅ Activity 3 |
| RF17 | Monitoraggio presenze | È possibile consultare, per ciascun evento, l'elenco delle registrazioni ricevute (presenze) e il totale dei posti prenotati. | ✅ Activity 3 |

## 3. Dati (v1)

### 3.1 Evento

| Campo | Tipo | Obbligatorio | Note |
|-------|------|--------------|------|
| Id | Guid / stringa univoca | Sì | Generato automaticamente dall'app |
| Titolo | Testo | Sì | Nome dell'evento |
| Data | Data | Sì | Data dell'evento |
| Ora | Ora | No | Ora di inizio (opzionale in v1) |
| Luogo | Testo | No | Luogo dell'evento |
| Descrizione | Testo libero | No | Note aggiuntive |

### 3.2 Registrazione (partecipazione a un evento)

| Campo | Tipo | Obbligatorio | Note |
|-------|------|--------------|------|
| EventId | Guid | Sì | Riferimento all'evento |
| Nome e cognome | Testo | Sì | Validato come campo obbligatorio |
| Email | Testo (formato email) | Sì | Validata come indirizzo email |
| Numero di posti | Numero (1-20) | Sì | Default 1 |

### 3.3 Presenza (traccia di una registrazione confermata)

| Campo | Tipo | Obbligatorio | Note |
|-------|------|--------------|------|
| Id | Guid | Sì | Generato automaticamente |
| EventId | Guid | Sì | Riferimento all'evento |
| Dati registrazione | Nome, email, posti | Sì | Copiati dalla registrazione |
| Data registrazione | Data/ora | Sì | Timestamp della registrazione |

> Il dettaglio della struttura del file JSON e della strategia di persistenza è definito in [05-modello-dati.md](./05-modello-dati.md) ed è già implementato: eventi e presenze sono salvati in `localStorage` in formato JSON.

## 4. Requisiti non funzionali

| ID | Requisito | Descrizione |
|----|-----------|--------------|
| RNF01 | Nessun backend | L'applicazione non deve dipendere da alcun server, database o API remota. |
| RNF02 | Persistenza locale | I dati devono persistere tra una sessione e l'altra sullo stesso dispositivo/browser, senza intervento dell'utente. |
| RNF03 | Semplicità UI | Interfaccia semplice e pulita, basata su Bootstrap 5. |
| RNF04 | Icone | Le icone utilizzate nell'interfaccia devono provenire da Font Awesome 6 Pro. |
| RNF05 | Componenti disaccoppiati | I componenti Blazor devono essere organizzati in modo disaccoppiato (separazione tra UI, logica e accesso ai dati). |
| RNF06 | Portabilità | L'app deve funzionare interamente lato client (Blazor WebAssembly), senza richiedere installazioni aggiuntive lato utente oltre al browser. |
| RNF07 | Gestione errori di routing | Percorsi inesistenti o malformati devono essere gestiti in modo controllato, senza eccezioni non gestite. |
| RNF08 | Scalabilità liste | L'interfaccia deve rimanere reattiva anche con un numero elevato di eventi/registrazioni. |

## 5. Fuori ambito per la v1 (rimandato a fasi successive)

Le seguenti funzionalità **non** fanno parte dell'MVP e verranno valutate in [05-funzionalita-avanzate.md](./05-funzionalita-avanzate.md):

- Categorie/tag per gli eventi e filtri di ricerca
- Promemoria/notifiche
- Gestione di più partecipanti/inviti oltre alla registrazione singola
- Esportazione/importazione manuale del file JSON (backup/ripristino)
- Ricorrenza degli eventi (eventi periodici)
- Multi-utente / condivisione eventi / autenticazione
- Tema chiaro/scuro personalizzabile
- Localizzazione multilingua

## 6. Criteri di accettazione MVP

- L'utente può creare un evento con titolo e data, e ritrovarlo nell'elenco dopo il ricaricamento della pagina. ✅
- L'utente può modificare ed eliminare un evento esistente. ✅
- Alla chiusura e riapertura del browser, gli eventi precedentemente inseriti sono ancora presenti. ✅
- Non è possibile salvare un evento privo di titolo o data. ✅
- L'utente può navigare dall'elenco eventi ai dettagli e da questi al modulo di registrazione tramite collegamenti coerenti. ✅
- Un percorso non valido mostra una pagina di errore invece di un'eccezione. ✅
- L'elenco eventi resta fluido anche con un centinaio di eventi di prova. ✅
- L'utente può registrarsi a un evento con nome, email e numero di posti; i campi non validi vengono segnalati e la registrazione non viene salvata finché non sono corretti. ✅
- Dopo una registrazione, i dati dell'utente restano disponibili nelle pagine successive della stessa sessione. ✅
- Per ogni evento è possibile consultare l'elenco delle presenze registrate. ✅

## 7. Domande aperte / decisioni da prendere nella fase successiva

- Tutte le domande aperte individuate in questa fase sono state risolte in [05-modello-dati.md](./05-modello-dati.md) (persistenza `localStorage` + JSON) e implementate. Eventuali nuove domande emergeranno con le funzionalità avanzate (vedi [08-funzionalita-avanzate.md](./08-funzionalita-avanzate.md)).

---

[← Torna alla roadmap](./00-roadmap.md)
