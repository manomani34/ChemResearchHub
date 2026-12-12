using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class AssignSampleViewModel
{
    [Required(ErrorMessage = "شناسه کاربر الزامی است.")]
    public string UserId { get; set; } = string.Empty;
}

public sealed class RejectSampleViewModel
{
    [Required(ErrorMessage = "دلیل رد نمونه الزامی است.")]
    [StringLength(
        1000,
        ErrorMessage = "دلیل رد نمونه نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد.")]
    public string Reason { get; set; } = string.Empty;
}