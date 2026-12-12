
using ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

namespace ChemResearchHub.Web.Areas.Admin.Models.LaboratoryCreationRequests;

public sealed class LaboratoryCreationRequestDetailsViewModel
{
    public LaboratoryCreationRequestDto Request { get; init; } = null!;

    public IReadOnlyList<LaboratoryRequestHistoryDto> History { get; init; }
        = Array.Empty<LaboratoryRequestHistoryDto>();

    public bool CanStartReview =>
        Request.Status == LaboratoryCreationRequestStatus.Submitted;

    public bool CanReview =>
        Request.Status == LaboratoryCreationRequestStatus.UnderReview;
}
