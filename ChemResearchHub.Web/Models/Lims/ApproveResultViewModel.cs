using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class ApproveResultViewModel
{
    [StringLength(2000)]
    public string? Comments { get; set; }
}