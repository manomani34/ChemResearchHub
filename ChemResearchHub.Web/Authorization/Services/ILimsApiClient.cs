using ChemResearchHub.Web.Models.Lims;

namespace ChemResearchHub.Web.Authorization.Services;

public interface ILimsApiClient
{
    Task<IReadOnlyCollection<LaboratoryListItemViewModel>> GetLaboratoriesAsync(
        CancellationToken cancellationToken = default);

    Task CreateLaboratoryAsync(
        CreateLaboratoryViewModel model,
        CancellationToken cancellationToken = default);

    Task<LaboratoryDetailsViewModel?> GetLaboratoryDetailsAsync(
        Guid laboratoryId,
        CancellationToken cancellationToken = default);

    Task UpdateLaboratoryAsync(
        Guid laboratoryId,
        EditLaboratoryViewModel model,
        CancellationToken cancellationToken = default);

    Task AddLaboratoryMemberAsync(
        Guid laboratoryId,
        AddLaboratoryMemberViewModel model,
        CancellationToken cancellationToken = default);

    Task RemoveLaboratoryMemberAsync(
        Guid laboratoryId,
        string userId,
        CancellationToken cancellationToken = default);

    Task ChangeLaboratoryMemberRoleAsync(
    Guid laboratoryId,
    string userId,
    ChangeLaboratoryMemberRoleViewModel model,
    CancellationToken cancellationToken = default);

}