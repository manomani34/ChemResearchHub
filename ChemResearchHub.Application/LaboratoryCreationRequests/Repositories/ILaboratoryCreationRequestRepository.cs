using ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

namespace ChemResearchHub.Application.LaboratoryCreationRequests.Repositories;

public interface ILaboratoryCreationRequestRepository
{
    Task<IReadOnlyList<LaboratoryCreationRequestDto>> GetAllAsync(
        LaboratoryCreationRequestStatus? status = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LaboratoryCreationRequestDto>> GetByRequesterAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<LaboratoryCreationRequestDetailsDto?> GetDetailsAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<LaboratoryCreationRequest?> GetEntityByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> IsActiveUserAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<bool> CodeExistsAsync(
        string code,
        int? excludedRequestId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(
     LaboratoryCreationRequest request,
     LaboratoryRequestHistory initialHistory,
     CancellationToken cancellationToken = default);

    Task AddHistoryAsync(
        LaboratoryRequestHistory history,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
