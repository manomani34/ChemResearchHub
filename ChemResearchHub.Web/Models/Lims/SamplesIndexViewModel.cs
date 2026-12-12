namespace ChemResearchHub.Web.Models.Lims;

public sealed class SamplesIndexViewModel
{
    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories
    {
        get;
    }

    public IReadOnlyCollection<SampleViewModel> Samples
    {
        get;
    }

    public Guid? SelectedLaboratoryId { get; }

    public string? ErrorMessage { get; }

    public int TotalCount => Samples.Count;

    public SamplesIndexViewModel(
        IReadOnlyCollection<LaboratoryListItemViewModel> laboratories,
        IReadOnlyCollection<SampleViewModel>? samples = null,
        Guid? selectedLaboratoryId = null,
        string? errorMessage = null)
    {
        Laboratories = laboratories;
        Samples = samples ?? [];
        SelectedLaboratoryId = selectedLaboratoryId;
        ErrorMessage = errorMessage;
    }
}