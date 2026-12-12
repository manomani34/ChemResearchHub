
using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class InstrumentsIndexViewModel
{
    public IReadOnlyCollection<InstrumentViewModel> Instruments { get; init; } = [];
    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories { get; init; } = [];
    public Guid? LaboratoryId { get; init; }
    public string? ErrorMessage { get; init; }

    public int TotalCount => Instruments.Count;
}

public sealed class InstrumentDetailsViewModel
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

    public IReadOnlyCollection<InstrumentMaintenanceViewModel> MaintenanceRecords { get; set; } = [];
}

public sealed class InstrumentMaintenanceViewModel
{
    public Guid Id { get; set; }
    public Guid InstrumentId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset ScheduledAt { get; set; }
    public string ScheduledByUserId { get; set; } = string.Empty;
    public DateTimeOffset? CompletedAt { get; set; }
    public string? CompletedByUserId { get; set; }
    public string? CompletionNotes { get; set; }

    public bool IsCompleted => CompletedAt.HasValue;
}

public sealed class RegisterInstrumentViewModel
{
    [Required]
    public Guid LaboratoryId { get; set; }

    [Required, StringLength(50)]
    public string InstrumentCode { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Manufacturer { get; set; }

    [StringLength(200)]
    public string? Model { get; set; }

    [StringLength(200)]
    public string? SerialNumber { get; set; }

    [StringLength(300)]
    public string? Location { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    public IReadOnlyCollection<LaboratoryListItemViewModel> AvailableLaboratories { get; set; } = [];
}

public sealed class UpdateInstrumentViewModel
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Manufacturer { get; set; }

    [StringLength(200)]
    public string? Model { get; set; }

    [StringLength(200)]
    public string? SerialNumber { get; set; }

    [StringLength(300)]
    public string? Location { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }
}

public sealed class ScheduleInstrumentMaintenanceViewModel
{
    [Required]
    public string Type { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTimeOffset ScheduledAt { get; set; }
}

public sealed class CompleteInstrumentMaintenanceViewModel
{
    [StringLength(2000)]
    public string? CompletionNotes { get; set; }
}

public sealed class MarkInstrumentOutOfServiceViewModel
{
    [Required, StringLength(1000)]
    public string Reason { get; set; } = string.Empty;
}
