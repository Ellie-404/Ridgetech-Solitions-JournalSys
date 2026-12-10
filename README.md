https://helsejournal.imavgs.no/

# JournalSys

Journalsystem for en helseinstitusjon, laget som skoleprosjekt. Systemet lar sekretærer og leger administrere pasienter, timer, prøver og notater.
Alle pasienter og leger er fiktive. Bruk aldri ekte personer eller ekte personnumre.

## Teknologi

- C# / ASP.NET Core (.NET 10)
- Razor Pages (frontend) og API-controllere (backend) i ett prosjekt
- SQLite-database (`journal.db`) via Entity Framework Core

## Kom i gang lokalt

Krever .NET 10 SDK.

```
git clone https://github.com/Ellie-404/Ridgetech-Solitions-JournalSys
cd Ridgetech-Solitions-JournalSys
dotnet run
```

Adressen står i terminalen (`Now listening on`).
Databasen `journal.db` lages automatisk første gang.
Endrer du en modell, må `journal.db` slettes (vi bruker ikke migrations ennå).

### Testbrukere (kun Development)

| Brukernavn | Passord    | Rolle     |
|------------|------------|-----------|
| admin      | Admin1234! | Admin     |
| lege       | Lege1234!  | Lege      |
| Sekretaer  | Sekr1234!  | Sekretaer |

Disse lages bare når `ASPNETCORE_ENVIRONMENT=Development`.

## Roller

- **Lege** og **Sekretaer**: lik tilgang til pasienter, timer, prøver og notater.
- **Admin** (lærer): kan i tillegg administrere brukere, deaktivere pasienter og se historikken.

## Funksjoner

- Opprette, søke etter og deaktivere pasienter (søk på fødselsdato, personnummer og navn)
- Pasientprofil med notater, timer og prøver, med oversikt over hvem som la til hva
- Timebestilling per lege: 30 minutter, 08:00 til 17:00, ingen overlapp, prioritet (Ledig, Vanlig, Haster), redigering og avbestilling
- Prøvekatalog og prøvesvar
- Legenotater
- Automatisk historikk (bare synlig for admin)
- Brukeradministrasjon: opprette, redigere og deaktivere brukere

## Deployment

| Krav | Verdi |
|------|-------|
| Runtime | .NET 10 (ASP.NET Core) |
| `JOURNAL_DB_PATH` | Sti til SQLite-fila, f.eks. `/var/lib/journalsys/journal.db`. Standard er `journal.db` i mappen appen kjører fra. Må være skrivbar og ligge på persistent volum, utenfor repo-mappa |
| `JOURNAL_ADMIN_PASSORD` | **Påkrevd.** Passord til brukeren `admin` ved første oppstart. Uten den lages ingen brukere |
| `ASPNETCORE_URLS` | Porten appen lytter på, f.eks. `http://+:8080` |
| `ASPNETCORE_ENVIRONMENT` | Skal **ikke** være `Development` på serveren |
| HTTPS | Appen har HTTPS-redirect. [Fyll ut sammen med OPS: reverse proxy/sertifikat] |

Admin-brukeren lages bare hvis `Users`-tabellen er tom. Settes passordet etter at databasen allerede finnes, må `journal.db` slettes først.

Start med tom database. Ingen andre eksterne tjenester trengs.

## Mappestruktur

```
Controllers/   API-endepunkter
Models/        Databasemodeller (blir tabeller)
Data/          JournalDbContext
Services/      HistoryService
Pages/         Razor Pages (frontend)
wwwroot/       CSS, JS, bilder
```

## Kjente begrensninger

- Ingen migrations: databasen må slettes ved modellendringer
- Alle innloggede leger og sekretærer ser alle pasienter (i tråd med kundens ønske)
- Brukernavn kan ikke endres etter opprettelse
- Oppgaver og besvarelser (`Assignment`, `Submission`) er ikke i bruk