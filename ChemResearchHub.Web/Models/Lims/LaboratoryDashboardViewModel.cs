namespace ChemResearchHub.Web.Models.Lims;

public sealed class LaboratoryDashboardViewModel
{
    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories { get; init; } = [];

    public string? ErrorMessage { get; init; }

    public int TotalCount => Laboratories.Count;
}