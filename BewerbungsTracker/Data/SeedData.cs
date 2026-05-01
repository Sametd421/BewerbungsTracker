using BewerbungsTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace BewerbungsTracker.Data;

public static class SeedData
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        if (await context.Applications.AnyAsync())
        {
            return;
        }

        var today = DateTime.Today;

        var applications = new List<Application>
        {
            new()
            {
                CompanyName = "Nordblick Consulting GmbH",
                Position = "Junior .NET Entwickler",
                Status = ApplicationStatus.Beworben,
                ApplicationDate = today.AddDays(-3),
                ContactPerson = "Frau Schneider",
                Notes = "Bewerbung über das Karriereportal eingereicht. Rückmeldung steht noch aus."
            },
            new()
            {
                CompanyName = "HanseSoft Solutions GmbH",
                Position = "ASP.NET Core Entwickler",
                Status = ApplicationStatus.Gespraech,
                ApplicationDate = today.AddDays(-7),
                ContactPerson = "Herr Becker",
                Notes = "Erstes Gespräch vereinbart. Fokus auf MVC, Entity Framework Core und SQLite."
            },
            new()
            {
                CompanyName = "RheinTech Systems AG",
                Position = "Softwareentwickler C#",
                Status = ApplicationStatus.Absage,
                ApplicationDate = today.AddDays(-12),
                ContactPerson = "Frau Wagner",
                Notes = "Absage nach Sichtung der Unterlagen. Profil war etwas zu juniorig für die Stelle."
            },
            new()
            {
                CompanyName = "Alpin Digital Services GmbH",
                Position = "Fullstack Entwickler .NET",
                Status = ApplicationStatus.Angebot,
                ApplicationDate = today.AddDays(-18),
                ContactPerson = "Herr Weber",
                Notes = "Positives Feedback nach technischem Gespräch. Angebot liegt zur Prüfung vor."
            },
            new()
            {
                CompanyName = "MetroLogistik IT GmbH",
                Position = "Backend Entwickler",
                Status = ApplicationStatus.Beworben,
                ApplicationDate = today.AddDays(-24),
                Notes = "Initiativbewerbung mit Schwerpunkt API-Entwicklung und Datenbankanbindung."
            },
            new()
            {
                CompanyName = "Stadtwerke Beispielstadt",
                Position = "Anwendungsentwickler .NET",
                Status = ApplicationStatus.Gespraech,
                ApplicationDate = today.AddDays(-31),
                ContactPerson = "Frau Fischer",
                Notes = "Telefonisches Kennenlernen abgeschlossen. Zweites Gespräch ist in Planung."
            },
            new()
            {
                CompanyName = "Finovia Services GmbH",
                Position = "C# Entwickler",
                Status = ApplicationStatus.Absage,
                ApplicationDate = today.AddDays(-43),
                Notes = "Absage nach Erstgespräch. Anforderungen passten stärker zu WPF-Erfahrung."
            },
            new()
            {
                CompanyName = "CampusCloud GmbH",
                Position = "Werkstudent Softwareentwicklung",
                Status = ApplicationStatus.Beworben,
                ApplicationDate = today.AddDays(-55),
                ContactPerson = "Herr Klein",
                Notes = "Bewerbung für flexible Teilzeitstelle neben Weiterbildung eingereicht."
            }
        };

        context.Applications.AddRange(applications);
        await context.SaveChangesAsync();
    }
}
