namespace ChemResearchHub.Web.Models.Lims;

public sealed class ResultDetailsViewModel
{
    public ResultViewModel Result { get; set; } = new();

    public IReadOnlyCollection<ResultEntryViewModel> Entries { get; set; } = [];

    public bool CanSubmit => Result.CanSubmit && Entries.Count > 0;

    public bool CanStartReview { get; set; }

    public bool CanApprove { get; set; }

    public bool CanReject { get; set; }

    public bool CanReturnToDraft { get; set; }

    public bool CanArchive => Result.CanArchive;
}