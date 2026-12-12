namespace ChemResearchHub.Web.Models.Lims;

public sealed class EditResultPageViewModel
{
    public Guid ResultId { get; set; }

    public UpdateResultViewModel Result { get; set; } = new();

    public IReadOnlyCollection<InstrumentViewModel> Instruments { get; set; } = [];
}