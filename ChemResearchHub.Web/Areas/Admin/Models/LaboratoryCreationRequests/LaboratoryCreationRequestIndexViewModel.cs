
using ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

namespace ChemResearchHub.Web.Areas.Admin.Models.LaboratoryCreationRequests;

public sealed class LaboratoryCreationRequestIndexViewModel
{
    public LaboratoryCreationRequestStatus? SelectedStatus { get; init; }

    public IReadOnlyList<LaboratoryCreationRequestDto> Requests { get; init; }
        = Array.Empty<LaboratoryCreationRequestDto>();
}
