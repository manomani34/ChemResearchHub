namespace ChemResearchHub.Web.Models.Lims;

public sealed class ExperimentViewModel
{
    public Guid Id { get; set; }

    public Guid LaboratoryId { get; set; }

    public Guid SampleId { get; set; }

    public string ExperimentCode { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = string.Empty;

    public string CreatedByUserId { get; set; } = string.Empty;

    public string? AssignedToUserId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public DateTimeOffset? StartedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public DateTimeOffset? ArchivedAt { get; set; }

    public bool CanEdit => Status == "Planned";

    public bool CanAssign =>
        Status is not ("Completed" or "Cancelled" or "Archived");

    public bool CanStart => Status == "Planned";

    public bool CanComplete => Status == "InProgress";

    public bool CanCancel =>
        Status is not ("Completed" or "Cancelled" or "Archived");

    public bool CanArchive =>
        Status is "Completed" or "Cancelled";
}