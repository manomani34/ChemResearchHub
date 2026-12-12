
namespace ChemResearchHub.Web.Models.Lims;

public sealed class SampleRequestsIndexViewModel
{
    public Guid? SelectedLaboratoryId { get; set; }

    public bool ShowPendingReview { get; set; }

    public bool CanCreate { get; set; }

    public bool CanReview { get; set; }

    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories { get; set; } = [];

    public IReadOnlyCollection<SampleRequestViewModel> Requests { get; set; } = [];
}
