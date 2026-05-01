using System.ComponentModel.DataAnnotations;
using System.Reflection;
using BewerbungsTracker.Models;

namespace BewerbungsTracker.Extensions;

public static class ApplicationStatusExtensions
{
    public static string GetDisplayName(this ApplicationStatus status)
    {
        var member = typeof(ApplicationStatus).GetMember(status.ToString()).FirstOrDefault();
        var displayAttribute = member?.GetCustomAttribute<DisplayAttribute>();

        return displayAttribute?.GetName() ?? status.ToString();
    }

    public static string GetBadgeClass(this ApplicationStatus status)
    {
        return status switch
        {
            ApplicationStatus.Beworben => "text-bg-primary",
            ApplicationStatus.Gespraech => "text-bg-info",
            ApplicationStatus.Absage => "text-bg-danger",
            ApplicationStatus.Angebot => "text-bg-success",
            _ => "text-bg-secondary"
        };
    }
}
