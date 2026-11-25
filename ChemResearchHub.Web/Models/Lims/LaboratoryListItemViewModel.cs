
namespace ChemResearchHub.Web.Models.Lims;

public sealed record LaboratoryListItemViewModel(
    Guid Id,
    string Name,
    string Code,
    string? Description,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    int MemberCount);
