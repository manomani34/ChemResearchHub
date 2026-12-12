using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class UpdateExperimentViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "عنوان آزمایش الزامی است.")]
    [StringLength(200, ErrorMessage = "عنوان آزمایش نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "توضیحات نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.")]
    public string? Description { get; set; }
}