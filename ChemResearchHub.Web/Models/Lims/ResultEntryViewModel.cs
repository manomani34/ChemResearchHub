namespace ChemResearchHub.Web.Models.Lims;

public sealed class ResultEntryViewModel
{
    public Guid Id { get; set; }

    public Guid ResultId { get; set; }

    public string ParameterName { get; set; } = string.Empty;

    public string ValueType { get; set; } = string.Empty;

    public string? Value { get; set; }

    public decimal? NumericValue { get; set; }

    public string? Unit { get; set; }

    public decimal? Uncertainty { get; set; }

    public string? Method { get; set; }

    public string? Notes { get; set; }
}