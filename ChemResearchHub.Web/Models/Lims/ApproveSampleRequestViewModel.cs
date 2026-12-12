
using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class ApproveSampleRequestViewModel
{
    [Required(ErrorMessage = "انتخاب آزمایشگاه الزامی است.")]
    public Guid LaboratoryId { get; set; }

    [StringLength(2000, ErrorMessage = "توضیحات نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.")]
    public string? Comments { get; set; }
}
