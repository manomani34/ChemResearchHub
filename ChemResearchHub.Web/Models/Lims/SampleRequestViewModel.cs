
namespace ChemResearchHub.Web.Models.Lims;

public sealed class SampleRequestViewModel
{
    public Guid Id { get; set; }
    public string RequestCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string SampleName { get; set; } = string.Empty;
    public string? SampleDescription { get; set; }
    public string RequestedSampleType { get; set; } = string.Empty;
    public string? SampleSource { get; set; }

    public string RequestedByUserId { get; set; } = string.Empty;
    public string? AssignedReviewerUserId { get; set; }

    public Guid? LaboratoryId { get; set; }
    public Guid? CreatedSampleId { get; set; }

    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public string? ReviewComments { get; set; }
    public string? RejectionReason { get; set; }
    public string? CancellationReason { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? ReviewStartedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? RejectedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime? FulfilledAt { get; set; }
}
