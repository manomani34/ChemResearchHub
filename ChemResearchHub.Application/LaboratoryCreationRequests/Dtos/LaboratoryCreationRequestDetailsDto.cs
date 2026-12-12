namespace ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;

public sealed class LaboratoryCreationRequestDetailsDto
{
    public LaboratoryCreationRequestDto Request { get; init; } = null!;

    public IReadOnlyList<LaboratoryRequestHistoryDto> History { get; init; }
        = Array.Empty<LaboratoryRequestHistoryDto>();
}
