
using ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

namespace ChemResearchHub.Web.Areas.User.Models.LaboratoryCreationRequests;

public sealed class LaboratoryCreationRequestDetailsViewModel
{
    public LaboratoryCreationRequestDto Request { get; init; } = null!;

    public IReadOnlyList<LaboratoryRequestHistoryDto> History { get; init; }
        = Array.Empty<LaboratoryRequestHistoryDto>();

    public bool CanEdit =>
        Request.Status is LaboratoryCreationRequestStatus.Draft
            or LaboratoryCreationRequestStatus.ChangesRequested;

    public bool CanSubmit => CanEdit;

    public bool CanCancel =>
        Request.Status is LaboratoryCreationRequestStatus.Draft
            or LaboratoryCreationRequestStatus.Submitted;
}
