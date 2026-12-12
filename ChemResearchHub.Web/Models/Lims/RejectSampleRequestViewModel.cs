
using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class RejectSampleRequestViewModel
{
    [Required(ErrorMessage = "دلیل رد درخواست الزامی است.")]
    [StringLength(2000, ErrorMessage = "دلیل رد درخواست نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.")]
    public string Reason { get; set; } = string.Empty;
}
