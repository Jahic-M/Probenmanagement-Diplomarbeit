# Meilenstein 2 – Datenbank und Backend

## Technologien

- C#
- ASP.NET Core
- Entity Framework Core
- SQLite

## Datenmodelle

- Bramme
- Probe
- Status
- Lagerplatz
- Benutzer
- Historie

## API-Endpunkte

### Proben

- GET /api/proben
- POST /api/proben
- GET /api/proben/{id}
- PATCH /api/proben/{id}/status
- PATCH /api/proben/{id}/lagerplatz

### Stammdaten

- GET /api/stammdaten/status
- GET /api/stammdaten/lagerplaetze
- GET /api/stammdaten/benutzer

### Statistik

- GET /api/statistik

## Ergebnis

Die Datenbankstruktur und das Backend sind funktionsfähig umgesetzt.