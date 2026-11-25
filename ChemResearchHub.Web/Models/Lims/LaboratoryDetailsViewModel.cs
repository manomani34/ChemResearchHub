
namespace ChemResearchHub.Web.Models.Lims;

public sealed class LaboratoryDetailsViewModel
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Code { get; init; } = string.Empty;

    public string? Description { get; init; }

    public string Status { get; init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? UpdatedAt { get; init; }

    public IReadOnlyCollection<LaboratoryMemberViewModel> Members { get; init; } = [];

    public string? ErrorMessage { get; init; }
}

public sealed record LaboratoryMemberViewModel(
    Guid Id,
    string UserId,
    string Role,
    DateTimeOffset JoinedAt);
