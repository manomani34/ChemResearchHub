using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

namespace ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;

public sealed class LaboratoryCreationRequestDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public string? Description { get; init; }

    public string InitialManagerUserId { get; init; } = string.Empty;
    public string InitialManagerName { get; init; } = string.Empty;

    public string RequestedByUserId { get; init; } = string.Empty;
    public string RequestedByUserName { get; init; } = string.Empty;

    public string? ReviewerUserId { get; init; }
    public string? ReviewerUserName { get; init; }

    public LaboratoryCreationRequestStatus Status { get; init; }

    public Guid? LimsLaboratoryId { get; init; }

    public DateTime CreatedAt { get; init; }
    public DateTime? SubmittedAtUtc { get; init; }
    public DateTime? ReviewedAtUtc { get; init; }

    public string ReferenceCode => $"LAB-REQ-{Id:D6}";

    public byte[] RowVersion { get; init; } = [];
}
