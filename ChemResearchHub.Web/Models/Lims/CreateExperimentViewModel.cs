using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class CreateExperimentViewModel
{
    [Required]
    public Guid LaboratoryId { get; set; }

    [Required(ErrorMessage = "انتخاب نمونه الزامی است.")]
    public Guid SampleId { get; set; }

    [Required(ErrorMessage = "کد آزمایش الزامی است.")]
    [StringLength(50, ErrorMessage = "کد آزمایش نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
    public string ExperimentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "عنوان آزمایش الزامی است.")]
    [StringLength(200, ErrorMessage = "عنوان آزمایش نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "توضیحات نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.")]
    public string? Description { get; set; }

    public IReadOnlyCollection<SampleViewModel> AvailableSamples { get; set; } = [];
}