using System.ComponentModel.DataAnnotations;
using BewerbungsTracker.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BewerbungsTracker.ViewModels;

public class ApplicationsIndexViewModel
{
    public IReadOnlyList<Application> Applications { get; set; } = [];

    [Display(Name = "Suchbegriff")]
    public string? SearchTerm { get; set; }

    [Display(Name = "Status")]
    public ApplicationStatus? SelectedStatus { get; set; }

    [Display(Name = "Von-Datum")]
    [DataType(DataType.Date)]
    public DateTime? FromDate { get; set; }

    [Display(Name = "Bis-Datum")]
    [DataType(DataType.Date)]
    public DateTime? ToDate { get; set; }

    public IReadOnlyList<SelectListItem> AvailableStatuses { get; set; } = [];

    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(SearchTerm)
        || SelectedStatus.HasValue
        || FromDate.HasValue
        || ToDate.HasValue;
}
