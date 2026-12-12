
using ChemResearchHub.Application.LaboratoryCreationRequests.Dtos;
using ChemResearchHub.Application.LaboratoryCreationRequests.Exceptions;
using ChemResearchHub.Application.LaboratoryCreationRequests.Interfaces;
using ChemResearchHub.Application.LaboratoryCreationRequests.Repositories;
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

namespace ChemResearchHub.Application.LaboratoryCreationRequests.Services;

public sealed class LaboratoryCreationRequestService
    : ILaboratoryCreationRequestService
{
    private readonly ILaboratoryCreationRequestRepository _repository;

    public LaboratoryCreationRequestService(
        ILaboratoryCreationRequestRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<LaboratoryCreationRequestDto>>
        GetMyRequestsAsync(
            string userId,
            CancellationToken cancellationToken = default)
    {
        EnsureUserId(userId);

        return _repository.GetByRequesterAsync(userId, cancellationToken);
    }

    public Task<IReadOnlyList<LaboratoryCreationRequestDto>>
        GetAllAsync(
            LaboratoryCreationRequestStatus? status = null,
            CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(status, cancellationToken);
    }

    public async Task<LaboratoryCreationRequestDetailsDto?> GetDetailsAsync(
        int requestId,
        string? currentUserId = null,
        bool isAdmin = false,
        CancellationToken cancellationToken = default)
    {
        if (requestId <= 0)
            return null;

        var details = await _repository.GetDetailsAsync(
            requestId, cancellationToken);

        if (details is null)
            return null;

        if (!isAdmin &&
            (string.IsNullOrWhiteSpace(currentUserId) ||
             !string.Equals(
                 details.Request.RequestedByUserId,
                 currentUserId,
                 StringComparison.OrdinalIgnoreCase)))
        {
            return null;
        }

        return details;
    }

    public async Task<int> CreateDraftAsync(
        string name,
        string code,
        string? description,
        string initialManagerUserId,
        string requestedByUserId,
        CancellationToken cancellationToken = default)
    {
        EnsureUserId(requestedByUserId);

        await EnsureActiveUserAsync(initialManagerUserId, cancellationToken);
        await EnsureCodeIsAvailableAsync(code, null, cancellationToken);

        var request = new LaboratoryCreationRequest(
            name, code, description, initialManagerUserId, requestedByUserId);

        var history = new LaboratoryRequestHistory(
            request,
            previousStatus: null,
            newStatus: LaboratoryCreationRequestStatus.Draft,
            performedByUserId: requestedByUserId,
            comment: "درخواست ایجاد آزمایشگاه ثبت شد.");

        await _repository.AddAsync(request, history, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return request.Id;
    }

    public async Task<bool> UpdateDraftAsync(
        int requestId,
        string name,
        string code,
        string? description,
        string initialManagerUserId,
        string userId,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default)
    {
        EnsureUserId(userId);

        var request = await GetRequestAsync(requestId, cancellationToken);
        if (request is null)
            return false;

        EnsureExpectedRowVersion(request, expectedRowVersion);

        await EnsureActiveUserAsync(initialManagerUserId, cancellationToken);
        await EnsureCodeIsAvailableAsync(code, requestId, cancellationToken);

        var previousStatus = request.Status;

        request.UpdateDetails(
            name, code, description, initialManagerUserId, userId);

        await AddHistoryAsync(
            request, previousStatus, request.Status, userId,
            "اطلاعات درخواست ویرایش شد.", cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> SubmitAsync(
        int requestId,
        string userId,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default)
    {
        EnsureUserId(userId);

        var request = await GetRequestAsync(requestId, cancellationToken);
        if (request is null)
            return false;

        EnsureExpectedRowVersion(request, expectedRowVersion);

        var previousStatus = request.Status;
        request.Submit(userId);

        await AddHistoryAsync(
            request, previousStatus, request.Status, userId,
            "درخواست برای بررسی ارسال شد.", cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> CancelAsync(
        int requestId,
        string userId,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default)
    {
        EnsureUserId(userId);

        var request = await GetRequestAsync(requestId, cancellationToken);
        if (request is null)
            return false;

        EnsureExpectedRowVersion(request, expectedRowVersion);

        var previousStatus = request.Status;
        request.Cancel(userId);

        await AddHistoryAsync(
            request, previousStatus, request.Status, userId,
            "درخواست توسط ثبت‌کننده لغو شد.", cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> StartReviewAsync(
        int requestId,
        string reviewerUserId,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default)
    {
        EnsureUserId(reviewerUserId);

        var request = await GetRequestAsync(requestId, cancellationToken);
        if (request is null)
            return false;

        EnsureExpectedRowVersion(request, expectedRowVersion);
        await EnsureActiveUserAsync(reviewerUserId, cancellationToken);

        var previousStatus = request.Status;
        request.StartReview(reviewerUserId);

        await AddHistoryAsync(
            request, previousStatus, request.Status, reviewerUserId,
            "بررسی درخواست آغاز شد.", cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RequestChangesAsync(
        int requestId,
        string reviewerUserId,
        string comment,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default)
    {
        EnsureUserId(reviewerUserId);

        var request = await GetRequestAsync(requestId, cancellationToken);
        if (request is null)
            return false;

        EnsureExpectedRowVersion(request, expectedRowVersion);

        var previousStatus = request.Status;
        request.RequestChanges(reviewerUserId, comment);

        await AddHistoryAsync(
            request, previousStatus, request.Status, reviewerUserId,
            comment, cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ApproveAsync(
        int requestId,
        string reviewerUserId,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default)
    {
        EnsureUserId(reviewerUserId);

        var request = await GetRequestAsync(requestId, cancellationToken);
        if (request is null)
            return false;

        EnsureExpectedRowVersion(request, expectedRowVersion);

        var previousStatus = request.Status;
        request.Approve(reviewerUserId);

        await AddHistoryAsync(
            request, previousStatus, request.Status, reviewerUserId,
            "درخواست ایجاد آزمایشگاه تأیید شد.", cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RejectAsync(
        int requestId,
        string reviewerUserId,
        string reason,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default)
    {
        EnsureUserId(reviewerUserId);

        var request = await GetRequestAsync(requestId, cancellationToken);
        if (request is null)
            return false;

        EnsureExpectedRowVersion(request, expectedRowVersion);

        var previousStatus = request.Status;
        request.Reject(reviewerUserId, reason);

        await AddHistoryAsync(
            request, previousStatus, request.Status, reviewerUserId,
            reason, cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private Task<LaboratoryCreationRequest?> GetRequestAsync(
        int requestId,
        CancellationToken cancellationToken)
    {
        if (requestId <= 0)
            return Task.FromResult<LaboratoryCreationRequest?>(null);

        return _repository.GetEntityByIdAsync(requestId, cancellationToken);
    }

    private async Task EnsureActiveUserAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        EnsureUserId(userId);

        if (!await _repository.IsActiveUserAsync(userId, cancellationToken))
        {
            throw new InvalidOperationException(
                "کاربر انتخاب‌شده وجود ندارد یا غیرفعال است.");
        }
    }

    private async Task EnsureCodeIsAvailableAsync(
        string code,
        int? excludedRequestId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException(
                "کد آزمایشگاه الزامی است.", nameof(code));

        var exists = await _repository.CodeExistsAsync(
            code.Trim(), excludedRequestId, cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException(
                "این کد آزمایشگاه قبلاً برای یک درخواست فعال ثبت شده است.");
        }
    }

    private async Task AddHistoryAsync(
        LaboratoryCreationRequest request,
        LaboratoryCreationRequestStatus previousStatus,
        LaboratoryCreationRequestStatus newStatus,
        string performedByUserId,
        string? comment,
        CancellationToken cancellationToken)
    {
        var history = new LaboratoryRequestHistory(
            request, previousStatus, newStatus, performedByUserId, comment);

        await _repository.AddHistoryAsync(history, cancellationToken);
    }

    private static void EnsureExpectedRowVersion(
        LaboratoryCreationRequest request,
        byte[] expectedRowVersion)
    {
        if (expectedRowVersion is null ||
            expectedRowVersion.Length == 0 ||
            request.RowVersion.Length == 0 ||
            !request.RowVersion.SequenceEqual(expectedRowVersion))
        {
            throw new LaboratoryRequestConcurrencyException();
        }
    }

    private static void EnsureUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException(
                "شناسه کاربر الزامی است.", nameof(userId));
        }
    }
}
