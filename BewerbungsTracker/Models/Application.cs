using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BewerbungsTracker.Models;

public class Application
{
    public int Id { get; set; }

    [Display(Name = "Firma")]
    [Required(ErrorMessage = "Bitte gib eine Firma ein.")]
    [StringLength(120, ErrorMessage = "Die Firma darf maximal 120 Zeichen lang sein.")]
    public string CompanyName { get; set; } = string.Empty;

    [Display(Name = "Position")]
    [Required(ErrorMessage = "Bitte gib eine Position ein.")]
    [StringLength(120, ErrorMessage = "Die Position darf maximal 120 Zeichen lang sein.")]
    public string Position { get; set; } = string.Empty;

    [Display(Name = "Status")]
    [Required(ErrorMessage = "Bitte wähle einen Status aus.")]
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Beworben;

    [Display(Name = "Bewerbungsdatum")]
    [Required(ErrorMessage = "Bitte gib ein Datum ein.")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime ApplicationDate { get; set; } = DateTime.Today;

    [Display(Name = "Ansprechpartner")]
    [StringLength(120, ErrorMessage = "Der Ansprechpartner darf maximal 120 Zeichen lang sein.")]
    public string? ContactPerson { get; set; }

    [Display(Name = "Notizen")]
    [StringLength(2000, ErrorMessage = "Die Notizen dürfen maximal 2000 Zeichen lang sein.")]
    public string? Notes { get; set; }

    [Display(Name = "Erstellt am")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Aktualisiert am")]
    public DateTime? UpdatedAt { get; set; }

    public string? UserId { get; set; }

    public IdentityUser? User { get; set; }
}
