namespace ChemResearchHub.Web.Models.Lims;

public sealed class ExperimentsIndexViewModel
{
    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories { get; }

    public IReadOnlyCollection<ExperimentViewModel> Experiments { get; }

    public Guid? SelectedLaboratoryId { get; }

    public string? ErrorMessage { get; }

    public int TotalCount => Experiments.Count;

    public ExperimentsIndexViewModel(
        IReadOnlyCollection<LaboratoryListItemViewModel> laboratories,
        IReadOnlyCollection<ExperimentViewModel>? experiments = null,
        Guid? selectedLaboratoryId = null,
        string? errorMessage = null)
    {
        Laboratories = laboratories;
        Experiments = experiments ?? [];
        SelectedLaboratoryId = selectedLaboratoryId;
        ErrorMessage = errorMessage;
    }
}