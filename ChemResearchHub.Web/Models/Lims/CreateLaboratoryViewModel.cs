
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class CreateLaboratoryViewModel
{
    [Required(ErrorMessage = "نام آزمایشگاه الزامی است.")]
    [StringLength(150)]
    [Display(Name = "نام آزمایشگاه")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "کد آزمایشگاه الزامی است.")]
    [StringLength(30)]
    [RegularExpression(
        @"^[a-zA-Z0-9_-]+$",
        ErrorMessage = "کد فقط می‌تواند شامل حروف انگلیسی، اعداد، خط تیره و زیرخط باشد.")]
    [Display(Name = "کد آزمایشگاه")]
    public string Code { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "انتخاب مدیر اولیه آزمایشگاه الزامی است.")]
    [Display(Name = "مدیر اولیه آزمایشگاه")]
    public string InitialManagerUserId { get; set; } = string.Empty;

    public IReadOnlyList<SelectListItem> AvailableManagers { get; set; }
        = Array.Empty<SelectListItem>();
}
