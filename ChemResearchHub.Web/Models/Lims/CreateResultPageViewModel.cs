namespace ChemResearchHub.Web.Models.Lims;

public sealed class CreateResultPageViewModel
{
    public CreateResultViewModel Result { get; set; } = new();

    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories { get; set; } = [];

    public IReadOnlyCollection<ExperimentViewModel> Experiments { get; set; } = [];

    public IReadOnlyCollection<SampleViewModel> Samples { get; set; } = [];

    public IReadOnlyCollection<InstrumentViewModel> Instruments { get; set; } = [];
}