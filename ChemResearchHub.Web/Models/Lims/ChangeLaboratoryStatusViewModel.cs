using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class ChangeLaboratoryStatusViewModel
{
    [Range(1, 2, ErrorMessage = "وضعیت انتخاب‌شده معتبر نیست.")]
    [Display(Name = "وضعیت آزمایشگاه")]
    public int Status { get; set; }
}