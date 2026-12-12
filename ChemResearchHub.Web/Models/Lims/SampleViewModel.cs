namespace ChemResearchHub.Web.Models.Lims;

public sealed class SampleViewModel
{
    public Guid Id { get; set; }

    public Guid LaboratoryId { get; set; }

    public string SampleCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? RejectionReason { get; set; }

    public string Type { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public string? Source { get; set; }

    public string? AssignedToUserId { get; set; }

    public string RegisteredByUserId { get; set; } = string.Empty;

    public DateTimeOffset RegisteredAt { get; set; }

    public DateTimeOffset? ReceivedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public DateTimeOffset? ArchivedAt { get; set; }
}