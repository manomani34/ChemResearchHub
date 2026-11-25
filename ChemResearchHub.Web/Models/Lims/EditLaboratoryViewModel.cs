
using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class EditLaboratoryViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "نام آزمایشگاه الزامی است.")]
    [StringLength(150, ErrorMessage = "نام آزمایشگاه نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.")]
    [Display(Name = "نام آزمایشگاه")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "کد آزمایشگاه الزامی است.")]
    [StringLength(30, ErrorMessage = "کد آزمایشگاه نمی‌تواند بیشتر از ۳۰ کاراکتر باشد.")]
    [RegularExpression(
        @"^[a-zA-Z0-9_-]+$",
        ErrorMessage = "کد فقط می‌تواند شامل حروف انگلیسی، اعداد، خط تیره و زیرخط باشد.")]
    [Display(Name = "کد آزمایشگاه")]
    public string Code { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "توضیحات نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد.")]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }
}
