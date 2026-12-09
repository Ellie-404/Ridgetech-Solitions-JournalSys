# Deploy – JournalSys

## Kjøre appen
- .NET-versjon: (fyll inn, f.eks. .NET 9)
- Start: `dotnet run` eller `dotnet publish -c Release` + `dotnet JournalSys.dll`

## Miljøvariabler (må settes på serveren)
| Variabel | Eksempel | Hva |
|---|---|---|
| `JOURNAL_DB_PATH` | `/var/lib/journalsys/journal.db` | Hvor SQLite-fila lagres. MÅ ligge utenfor repo-mappa. |
| `PASSORD` | (hemmelig) | Passord for admin-brukeren som lages ved første oppstart |
| `ASPNETCORE_ENVIRONMENT` | `Production` | Sett til `Development` bare for testing (lager testbrukere) |

## Database
- SQLite, én fil. Lages automatisk ved første oppstart (`EnsureCreated`).
- Skal IKKE ligge i Git.
- Ta backup/snapshot før databasen slettes eller appen oppdateres med endrede modeller.
- Hvis loggen viser `no such column`: modellene er endret. Ta backup, slett fila, start på nytt.

## Oppdatere til ny versjon
1. `git pull`
2. Bygg og restart appen
3. Databasen skal stå urørt

## Kontakt
Frontend: Elise · Backend: Kristoffer