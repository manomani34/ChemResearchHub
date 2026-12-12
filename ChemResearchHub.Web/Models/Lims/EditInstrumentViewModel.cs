using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class EditInstrumentViewModel : IValidatableObject
{
    public Guid Id { get; set; }
    public Guid LaboratoryId { get; set; }
    public string InstrumentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام تجهیز الزامی است.")]
    [StringLength(200)]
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
        if (Type is < 1 or > 9 && Type != 99)
            yield return new ValidationResult(
                "نوع تجهیز انتخاب‌شده معتبر نیست.",
                [nameof(Type)]);
    }

    public static EditInstrumentViewModel FromInstrument(InstrumentViewModel instrument)
    {
        ArgumentNullException.ThrowIfNull(instrument);

        return new EditInstrumentViewModel
        {
            Id = instrument.Id,
            LaboratoryId = instrument.LaboratoryId,
            InstrumentCode = instrument.InstrumentCode,
            Name = instrument.Name,
            Type = Enum.TryParse<InstrumentTypeValue>(instrument.Type, true, out var type)
                ? (int)type
                : 99,
            Manufacturer = instrument.Manufacturer,
            Model = instrument.Model,
            SerialNumber = instrument.SerialNumber,
            Location = instrument.Location,
            Description = instrument.Description
        };
    }

    private enum InstrumentTypeValue
    {
        NmrSpectrometer = 1,
        MassSpectrometer = 2,
        Chromatograph = 3,
        Spectrophotometer = 4,
        Microscope = 5,
        Centrifuge = 6,
        Balance = 7,
        PhMeter = 8,
        ThermalAnalyzer = 9,
        Other = 99
    }
}
