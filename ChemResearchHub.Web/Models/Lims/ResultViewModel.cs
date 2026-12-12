namespace ChemResearchHub.Web.Models.Lims;

public sealed class ResultViewModel
{
    public Guid Id { get; set; }

    public Guid LaboratoryId { get; set; }

    public Guid ExperimentId { get; set; }

    public Guid SampleId { get; set; }

    public Guid? InstrumentId { get; set; }

    public string ResultCode { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = string.Empty;

    public string CreatedByUserId { get; set; } = string.Empty;

    public string? SubmittedByUserId { get; set; }

    public string? ReviewedByUserId { get; set; }

    public string? ReviewComments { get; set; }

    public string? RejectionReason { get; set; }

    public string? ArchivedByUserId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? SubmittedAt { get; set; }

    public DateTimeOffset? ReviewedAt { get; set; }

    public DateTimeOffset? ArchivedAt { get; set; }

    public bool CanEdit =>
        string.Equals(Status, "Draft", StringComparison.OrdinalIgnoreCase);

    public bool CanManageEntries =>
        string.Equals(Status, "Draft", StringComparison.OrdinalIgnoreCase);

    public bool CanSubmit =>
        string.Equals(Status, "Draft", StringComparison.OrdinalIgnoreCase);

    public bool CanStartReview =>
        string.Equals(Status, "Submitted", StringComparison.OrdinalIgnoreCase);

    public bool CanApproveOrReject =>
        string.Equals(Status, "UnderReview", StringComparison.OrdinalIgnoreCase);

    public bool CanReturnToDraft =>
        string.Equals(Status, "Rejected", StringComparison.OrdinalIgnoreCase);

    public bool CanArchive =>
        string.Equals(Status, "Approved", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(Status, "Rejected", StringComparison.OrdinalIgnoreCase);

    public bool IsReadOnly =>
        string.Equals(Status, "Archived", StringComparison.OrdinalIgnoreCase);
}
