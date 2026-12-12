using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class CreateResultViewModel
{
    [Required]
    public Guid LaboratoryId { get; set; }

    [Required]
    public Guid ExperimentId { get; set; }

    [Required]
    public Guid SampleId { get; set; }

    public Guid? InstrumentId { get; set; }

    [Required]
    [StringLength(50)]
    [RegularExpression(
        @"^[A-Z0-9_-]+$",
        ErrorMessage = "Result code must contain only uppercase letters, numbers, hyphens and underscores.")]
    public string ResultCode { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; set; }
}