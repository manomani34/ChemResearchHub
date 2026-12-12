using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class RegisterSampleViewModel
{
    [Required]
    public Guid LaboratoryId { get; set; }

    [Required(ErrorMessage = "کد نمونه الزامی است.")]
    [StringLength(50, ErrorMessage = "کد نمونه نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
    public string SampleCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام نمونه الزامی است.")]
    [StringLength(200, ErrorMessage = "نام نمونه نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "توضیحات نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.")]
    public string? Description { get; set; }

    [Range(1, 99, ErrorMessage = "نوع نمونه معتبر نیست.")]
    public int Type { get; set; } = 1;

    [Range(1, 4, ErrorMessage = "اولویت نمونه معتبر نیست.")]
    public int Priority { get; set; } = 2;

    [StringLength(250, ErrorMessage = "منبع نمونه نمی‌تواند بیشتر از ۲۵۰ کاراکتر باشد.")]
    public string? Source { get; set; }
}