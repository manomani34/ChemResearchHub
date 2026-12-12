
namespace ChemResearchHub.Web.Models.Lims;

public sealed class SampleRequestDetailsViewModel
{
    public SampleRequestViewModel Request { get; set; } = new();

    public LaboratoryDetailsViewModel? Laboratory { get; set; }

    public SampleViewModel? CreatedSample { get; set; }

    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories { get; set; } = [];

    public IReadOnlyCollection<SampleViewModel> Samples { get; set; } = [];

    public bool CanEdit { get; set; }
    public bool CanSubmit { get; set; }
    public bool CanStartReview { get; set; }
    public bool CanApprove { get; set; }
    public bool CanReject { get; set; }
    public bool CanCancel { get; set; }
    public bool CanFulfill { get; set; }
}
