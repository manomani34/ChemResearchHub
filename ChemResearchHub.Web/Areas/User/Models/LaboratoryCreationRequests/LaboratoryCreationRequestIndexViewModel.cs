
using ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;

namespace ChemResearchHub.Web.Areas.User.Models.LaboratoryCreationRequests;

public sealed class LaboratoryCreationRequestIndexViewModel
{
    public IReadOnlyList<LaboratoryCreationRequestDto> Requests { get; init; }
        = Array.Empty<LaboratoryCreationRequestDto>();
}
