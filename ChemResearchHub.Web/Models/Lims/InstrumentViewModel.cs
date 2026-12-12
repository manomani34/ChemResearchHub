namespace ChemResearchHub.Web.Models.Lims;

public sealed class InstrumentViewModel
{
    public Guid Id { get; set; }

    public Guid LaboratoryId { get; set; }

    public string InstrumentCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Manufacturer { get; set; }

    public string? Model { get; set; }

    public string? SerialNumber { get; set; }

    public string Type { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? Location { get; set; }

    public string? Description { get; set; }

    public DateTimeOffset RegisteredAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? RetiredAt { get; set; }

    public bool CanBeSelected =>
        string.Equals(Status, "Available", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(Status, "InUse", StringComparison.OrdinalIgnoreCase);
}

