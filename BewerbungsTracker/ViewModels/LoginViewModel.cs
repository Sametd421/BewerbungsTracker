using System.ComponentModel.DataAnnotations;

namespace BewerbungsTracker.ViewModels;

public class LoginViewModel
{
    [Display(Name = "E-Mail")]
    [Required(ErrorMessage = "Bitte gib deine E-Mail-Adresse ein.")]
    [EmailAddress(ErrorMessage = "Bitte gib eine gültige E-Mail-Adresse ein.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Passwort")]
    [Required(ErrorMessage = "Bitte gib dein Passwort ein.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Angemeldet bleiben")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
