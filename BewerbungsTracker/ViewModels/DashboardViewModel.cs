using BewerbungsTracker.Models;

namespace BewerbungsTracker.ViewModels;

public class DashboardViewModel
{
    public int TotalApplications { get; set; }

    public int AppliedApplications { get; set; }

    public int OpenApplications { get; set; }

    public int Interviews { get; set; }

    public int Rejections { get; set; }

    public int Offers { get; set; }

    public IReadOnlyList<Application> LatestApplications { get; set; } = [];
}
