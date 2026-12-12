using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class UpdateSampleViewModel
{
    public Guid Id { get; set; }

    public Guid LaboratoryId { get; set; }

    public string SampleCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام نمونه الزامی است.")]
    [StringLength(200, ErrorMessage = "نام نمونه نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "توضیحات نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.")]
    public string? Description { get; set; }

    [StringLength(250, ErrorMessage = "منبع نمونه نمی‌تواند بیشتر از ۲۵۰ کاراکتر باشد.")]
    public string? Source { get; set; }
}