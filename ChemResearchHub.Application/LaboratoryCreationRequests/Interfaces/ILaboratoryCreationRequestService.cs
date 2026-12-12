
using ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

namespace ChemResearchHub.Application.LaboratoryCreationRequests.Interfaces;

public interface ILaboratoryCreationRequestService
{
    Task<IReadOnlyList<LaboratoryCreationRequestDto>> GetMyRequestsAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LaboratoryCreationRequestDto>> GetAllAsync(
        LaboratoryCreationRequestStatus? status = null,
        CancellationToken cancellationToken = default);

    Task<LaboratoryCreationRequestDetailsDto?> GetDetailsAsync(
        int requestId,
        string? currentUserId = null,
        bool isAdmin = false,
        CancellationToken cancellationToken = default);

    Task<int> CreateDraftAsync(
        string name,
        string code,
        string? description,
        string initialManagerUserId,
        string requestedByUserId,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateDraftAsync(
        int requestId,
        string name,
        string code,
        string? description,
        string initialManagerUserId,
        string userId,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default);

    Task<bool> SubmitAsync(
        int requestId,
        string userId,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default);

    Task<bool> CancelAsync(
        int requestId,
        string userId,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default);

    Task<bool> StartReviewAsync(
        int requestId,
        string reviewerUserId,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default);

    Task<bool> RequestChangesAsync(
        int requestId,
        string reviewerUserId,
        string comment,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default);

    Task<bool> ApproveAsync(
        int requestId,
        string reviewerUserId,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default);

    Task<bool> RejectAsync(
        int requestId,
        string reviewerUserId,
        string reason,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default);
}
