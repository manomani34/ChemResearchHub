using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class AssignExperimentViewModel
{
    [Required(ErrorMessage = "شناسه کاربر الزامی است.")]
    [StringLength(150)]
    public string UserId { get; set; } = string.Empty;
}

public sealed class CancelExperimentViewModel
{
    [Required(ErrorMessage = "دلیل لغو آزمایش الزامی است.")]
    [StringLength(1000, ErrorMessage = "دلیل لغو نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد.")]
    public string Reason { get; set; } = string.Empty;
}