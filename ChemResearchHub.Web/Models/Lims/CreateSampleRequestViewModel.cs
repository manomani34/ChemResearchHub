
using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class CreateSampleRequestViewModel
{
    [Required(ErrorMessage = "کد درخواست الزامی است.")]
    [StringLength(50, ErrorMessage = "کد درخواست نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
    public string RequestCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "عنوان درخواست الزامی است.")]
    [StringLength(200, ErrorMessage = "عنوان نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "توضیحات نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "نام نمونه الزامی است.")]
    [StringLength(200, ErrorMessage = "نام نمونه نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
    public string SampleName { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "توضیحات نمونه نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.")]
    public string? SampleDescription { get; set; }

    [Range(1, 99, ErrorMessage = "نوع نمونه معتبر نیست.")]
    public int RequestedSampleType { get; set; } = 1;

    [StringLength(250, ErrorMessage = "منبع نمونه نمی‌تواند بیشتر از ۲۵۰ کاراکتر باشد.")]
    public string? SampleSource { get; set; }

    [Range(1, 4, ErrorMessage = "اولویت درخواست معتبر نیست.")]
    public int Priority { get; set; } = 2;
}
