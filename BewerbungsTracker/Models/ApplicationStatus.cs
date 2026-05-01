using System.ComponentModel.DataAnnotations;

namespace BewerbungsTracker.Models;

public enum ApplicationStatus
{
    [Display(Name = "Beworben")]
    Beworben = 0,

    [Display(Name = "Gespräch")]
    Gespraech = 1,

    [Display(Name = "Absage")]
    Absage = 2,

    [Display(Name = "Angebot")]
    Angebot = 3
}
