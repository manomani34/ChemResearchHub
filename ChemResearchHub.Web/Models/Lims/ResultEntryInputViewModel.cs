using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class ResultEntryInputViewModel
{
    [Required]
    [StringLength(150)]
    public string ParameterName { get; set; } = string.Empty;

    [Required]
    public string ValueType { get; set; } = "Numeric";

    [StringLength(4000)]
    public string? Value { get; set; }

    public decimal? NumericValue { get; set; }

    [StringLength(50)]
    public string? Unit { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? Uncertainty { get; set; }

    [StringLength(200)]
    public string? Method { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }
}