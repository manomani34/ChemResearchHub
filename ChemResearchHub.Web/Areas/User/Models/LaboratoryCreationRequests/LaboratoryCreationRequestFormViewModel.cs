
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ChemResearchHub.Web.Areas.User.Models.LaboratoryCreationRequests;

public sealed class LaboratoryCreationRequestFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام آزمایشگاه الزامی است.")]
    [StringLength(150, ErrorMessage = "نام آزمایشگاه نباید بیشتر از ۱۵۰ کاراکتر باشد.")]
    [Display(Name = "نام آزمایشگاه")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "کد آزمایشگاه الزامی است.")]
    [StringLength(30, ErrorMessage = "کد آزمایشگاه نباید بیشتر از ۳۰ کاراکتر باشد.")]
    [RegularExpression(
        @"^[A-Za-z0-9_-]+$",
        ErrorMessage = "کد فقط می‌تواند شامل حروف انگلیسی، اعداد، خط تیره و زیرخط باشد.")]
    [Display(Name = "کد آزمایشگاه")]
    public string Code { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "توضیحات نباید بیشتر از ۱۰۰۰ کاراکتر باشد.")]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "انتخاب مدیر اولیه الزامی است.")]
    [Display(Name = "مدیر اولیه آزمایشگاه")]
    public string InitialManagerUserId { get; set; } = string.Empty;

    public string? RowVersion { get; set; }

    public IReadOnlyList<SelectListItem> AvailableManagers { get; set; }
        = Array.Empty<SelectListItem>();
}
