using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class CreateInstrumentViewModel : IValidatableObject
{
    [Required(ErrorMessage = "انتخاب آزمایشگاه الزامی است.")]
    public Guid LaboratoryId { get; set; }

    [Required(ErrorMessage = "کد تجهیز الزامی است.")]
    [StringLength(50, ErrorMessage = "کد تجهیز نباید بیشتر از ۵۰ کاراکتر باشد.")]
    public string InstrumentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام تجهیز الزامی است.")]
    [StringLength(200, ErrorMessage = "نام تجهیز نباید بیشتر از ۲۰۰ کاراکتر باشد.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 99, ErrorMessage = "نوع تجهیز معتبر نیست.")]
    public int Type { get; set; }

    [StringLength(150)]
    public string? Manufacturer { get; set; }

    [StringLength(150)]
    public string? Model { get; set; }

    [StringLength(150)]
    public string? SerialNumber { get; set; }

    [StringLength(200)]
    public string? Location { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (LaboratoryId == Guid.Empty)
            yield return new ValidationResult(
                "انتخاب آزمایشگاه الزامی است.",
                [nameof(LaboratoryId)]);

        if (Type is < 1 or > 9 && Type != 99)
            yield return new ValidationResult(
                "نوع تجهیز انتخاب‌شده معتبر نیست.",
                [nameof(Type)]);
    }
}
