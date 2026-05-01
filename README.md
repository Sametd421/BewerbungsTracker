# BewerbungsTracker

BewerbungsTracker ist eine ASP.NET-Core-MVC-Webanwendung zur strukturierten Verwaltung von Bewerbungsprozessen. Das Projekt zeigt eine praxisnahe Umsetzung von CRUD-Funktionen, Datenbankzugriff mit Entity Framework Core, einem einfachen Dashboard und einer professionellen Benutzeroberfläche mit Bootstrap.

## Kurzbeschreibung

Die Anwendung unterstützt Bewerberinnen und Bewerber dabei, laufende Bewerbungen zentral zu erfassen, den aktuellen Status zu verfolgen und wichtige Informationen wie Ansprechpartner, Bewerbungsdatum und Notizen übersichtlich zu speichern.

## Motivation

Im Bewerbungsprozess entstehen schnell viele parallele Kontakte, Termine und Rückmeldungen. Dieses Projekt bildet genau diesen realistischen Anwendungsfall ab:

- Bewerbungen strukturiert verwalten
- Status jeder Bewerbung nachvollziehen
- Ansprechpartner und Notizen speichern
- Über ein Dashboard eine schnelle Auswertung erhalten
- Bewerbungsdaten lokal und nachvollziehbar persistieren

## Funktionen

- Bewerbungen erfassen, anzeigen, bearbeiten und löschen
- Statusverwaltung mit den Werten `Beworben`, `Gespraech`, `Absage` und `Angebot`
- Benutzerfreundliche Anzeige des technischen Enum-Werts `Gespraech` als `Gespräch`
- Ansprechpartner und optionale Notizen pro Bewerbung
- Dashboard mit Statistiken zu Gesamtzahl, offenen Bewerbungen, Gesprächen, Absagen und Angeboten
- Such- und Filterfunktionen nach Firma, Position, Status und Bewerbungsdatum
- Lokale SQLite-Datenbank
- EF-Core-Migrations für nachvollziehbare Datenbankschema-Änderungen
- Seed-Daten für einen aussagekräftigen ersten Start
- Einfache Login-, Registrierungs- und Logout-Funktion mit ASP.NET Core Identity
- Benutzerbezogene Bewerbungen: angemeldete Nutzer sehen nur ihre eigenen Einträge
- Deutsche Benutzeroberfläche mit responsivem Bootstrap-Layout

## Technologien

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQLite
- Razor Views
- Bootstrap
- ASP.NET Core Identity
- .NET 10

## Screenshots

Die folgenden Platzhalter können durch echte Screenshots aus der Anwendung ersetzt werden:

### Dashboard

![Dashboard Screenshot](docs/screenshots/dashboard.png)

### Bewerbungsübersicht

![Bewerbungsübersicht Screenshot](docs/screenshots/bewerbungen.png)

### Bewerbungsformular

![Formular Screenshot](docs/screenshots/formular.png)

## Installation und Start

Voraussetzungen:

- .NET 10 SDK
- Optional: lokal installiertes oder per Tool-Manifest verfügbares `dotnet-ef`

Projekt wiederherstellen:

```powershell
dotnet restore
```

EF-Core-Tooling wiederherstellen, falls ein lokales Tool-Manifest verwendet wird:

```powershell
dotnet tool restore
```

Datenbank mit den vorhandenen Migrationen aktualisieren:

```powershell
dotnet ef database update --project .\BewerbungsTracker\BewerbungsTracker.csproj
```

Anwendung starten:

```powershell
dotnet run --project .\BewerbungsTracker\BewerbungsTracker.csproj
```

Die Anwendung ist danach standardmäßig über die in der Konsole angezeigte lokale URL erreichbar, zum Beispiel:

```text
http://localhost:5188
```

## Datenbank

Das Projekt verwendet SQLite als lokale Datenbank. Die Verbindung wird in `appsettings.json` konfiguriert. Entity Framework Core verwaltet das Datenbankschema über Migrationen.

Beim Start der Anwendung wird die Datenbank automatisch migriert. Zusätzlich werden Demo-Daten eingefügt, wenn noch keine Bewerbungen vorhanden sind. Dadurch sind Dashboard und Bewerbungsübersicht direkt nach dem ersten Start aussagekräftig.

Wichtige Befehle:

```powershell
dotnet ef migrations add NameDerMigration --project .\BewerbungsTracker\BewerbungsTracker.csproj
dotnet ef database update --project .\BewerbungsTracker\BewerbungsTracker.csproj
```

## Projektstruktur

```text
BewerbungsTracker/
|-- Controllers/     MVC-Controller für Dashboard, Bewerbungen und Account-Funktionen
|-- Data/            ApplicationDbContext, EF-Core-Konfiguration und Seed-Daten
|-- Migrations/      EF-Core-Migrationen für SQLite und Identity
|-- Models/          Domain-Modelle wie Application und ApplicationStatus
|-- ViewModels/      ViewModels für Dashboard, Filter, Login und Registrierung
|-- Views/           Razor Views für UI, CRUD-Seiten und Layout
`-- wwwroot/         Statische Dateien wie CSS, JavaScript und Bootstrap
```

## Lernziele

Mit dem Projekt werden zentrale Konzepte moderner ASP.NET-Core-Entwicklung gezeigt:

- CRUD mit ASP.NET Core MVC
- Datenbankzugriff mit Entity Framework Core
- SQLite als lokale relationale Datenbank
- MVC-Struktur mit Models, Views, Controllern und ViewModels
- Validierung mit DataAnnotations
- Dashboard-Auswertungen mit EF-Core-Abfragen
- Such- und Filterfunktionen ohne JavaScript-Zwang
- Benutzerverwaltung mit ASP.NET Core Identity
- Saubere, responsive UI mit Bootstrap
- Nachvollziehbare Datenbankentwicklung mit Migrationen

## Mögliche Erweiterungen

- Export von Bewerbungen als CSV oder PDF
- Erinnerungen für Rückmeldungen und Fristen
- Bewerbungsfristen und Wiedervorlagen
- Datei-Upload für Lebenslauf, Anschreiben und Zeugnisse
- Diagramme für Bewerbungsstatus und zeitliche Entwicklung
- Rollen- oder Admin-Bereich
- E-Mail-Benachrichtigungen
- Erweiterte Sortierung und Paginierung

## Hinweis

Dieses Projekt ist als Portfolio-Projekt konzipiert. Der Fokus liegt auf einer klaren MVC-Struktur, nachvollziehbarer Datenhaltung, einer professionellen Oberfläche und einem realistischen fachlichen Anwendungsfall.
