using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

namespace ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;

public sealed class LaboratoryRequestHistoryDto
{
    public int Id { get; init; }
    public int RequestId { get; init; }

    public LaboratoryCreationRequestStatus? PreviousStatus { get; init; }
    public LaboratoryCreationRequestStatus NewStatus { get; init; }

    public string PerformedByUserId { get; init; } = string.Empty;
    public string PerformedByUserName { get; init; } = string.Empty;

    public string? Comment { get; init; }
    public DateTime CreatedAt { get; init; }
}
