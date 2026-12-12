using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class ProtocolIndexViewModel
{
    public IReadOnlyCollection<ProtocolViewModel> Protocols { get; set; } = [];

    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories { get; set; } = [];

    public Guid? LaboratoryId { get; set; }

    public string? ErrorMessage { get; set; }

    public int TotalCount => Protocols.Count;
}

public sealed class ProtocolViewModel
{
    public Guid Id { get; set; }

    public Guid LaboratoryId { get; set; }

    public string ProtocolCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Version { get; set; }

    public string Status { get; set; } = string.Empty;

    public string CreatedByUserId { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? ActivatedAt { get; set; }

    public DateTimeOffset? DeprecatedAt { get; set; }

    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class ProtocolStepViewModel
{
    public Guid Id { get; set; }

    public Guid ProtocolId { get; set; }

    public int Sequence { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Instruction { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public bool IsRequired { get; set; }

    public decimal? TargetValue { get; set; }

    public string? TargetUnit { get; set; }

    public decimal? MinimumValue { get; set; }

    public decimal? MaximumValue { get; set; }

    public string? Notes { get; set; }
}

public sealed class ProtocolDetailsViewModel
{
    public ProtocolViewModel Protocol { get; set; } = new();

    public IReadOnlyCollection<ProtocolStepViewModel> Steps { get; set; } = [];
}

public sealed class CreateProtocolViewModel
{
    [Required]
    public Guid LaboratoryId { get; set; }

    [Required, StringLength(50)]
    public string ProtocolCode { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; set; }

    [Required, StringLength(50)]
    public string Version { get; set; } = string.Empty;

    public IReadOnlyCollection<LaboratoryListItemViewModel> AvailableLaboratories { get; set; } = [];
}

public sealed class UpdateProtocolViewModel
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; set; }

    [Required, StringLength(50)]
    public string Version { get; set; } = string.Empty;
}

public sealed class ProtocolStepInputViewModel
{
    [Range(1, int.MaxValue)]
    public int Sequence { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Instruction { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = "instruction";

    public bool IsRequired { get; set; } = true;

    public decimal? TargetValue { get; set; }

    [StringLength(50)]
    public string? TargetUnit { get; set; }

    public decimal? MinimumValue { get; set; }

    public decimal? MaximumValue { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}