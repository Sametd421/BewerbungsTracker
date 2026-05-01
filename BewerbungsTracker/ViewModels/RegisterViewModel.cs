using System.ComponentModel.DataAnnotations;

namespace BewerbungsTracker.ViewModels;

public class RegisterViewModel
{
    [Display(Name = "E-Mail")]
    [Required(ErrorMessage = "Bitte gib deine E-Mail-Adresse ein.")]
    [EmailAddress(ErrorMessage = "Bitte gib eine gültige E-Mail-Adresse ein.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Passwort")]
    [Required(ErrorMessage = "Bitte gib ein Passwort ein.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Das Passwort muss mindestens 6 Zeichen lang sein.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Passwort bestätigen")]
    [Required(ErrorMessage = "Bitte bestätige dein Passwort.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Die Passwörter stimmen nicht überein.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
