namespace ChemResearchHub.Web.Models.Lims;

public sealed class ResultsIndexViewModel
{
    public Guid? SelectedLaboratoryId { get; set; }

    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories { get; set; } = [];

    public IReadOnlyCollection<ResultViewModel> Results { get; set; } = [];
}