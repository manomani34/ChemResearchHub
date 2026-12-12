using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class RejectResultViewModel
{
    [Required]
    [StringLength(2000)]
    public string Reason { get; set; } = string.Empty;
}