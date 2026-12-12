using ChemResearchHub.Domain.Common;

namespace ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

public class LaboratoryCreationRequest : BaseEntity
{
    private LaboratoryCreationRequest()
    {
    }

    public LaboratoryCreationRequest(
        string name,
        string code,
        string? description,
        string initialManagerUserId,
        string requestedByUserId)
    {
        SetDetails(name, code, description);

        InitialManagerUserId = NormalizeRequired(
            initialManagerUserId,
            nameof(initialManagerUserId));

        RequestedByUserId = NormalizeRequired(
            requestedByUserId,
            nameof(requestedByUserId));

        Status = LaboratoryCreationRequestStatus.Draft;
    }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public string InitialManagerUserId { get; private set; } = string.Empty;

    public string RequestedByUserId { get; private set; } = string.Empty;

    public string? ReviewerUserId { get; private set; }

    public LaboratoryCreationRequestStatus Status { get; private set; }

    public Guid? LimsLaboratoryId { get; private set; }

    public DateTime? SubmittedAtUtc { get; private set; }

    public DateTime? ReviewedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];


    public void UpdateDetails(
        string name,
        string code,
        string? description,
        string initialManagerUserId,
        string userId)
    {
        EnsureOwner(userId);

        if (Status is not (
            LaboratoryCreationRequestStatus.Draft or
            LaboratoryCreationRequestStatus.ChangesRequested))
        {
            throw new InvalidOperationException(
                "Only draft or changes-requested requests can be edited.");
        }

        SetDetails(name, code, description);

        InitialManagerUserId = NormalizeRequired(
            initialManagerUserId,
            nameof(initialManagerUserId));
    }

    public void Submit(string userId)
    {
        EnsureOwner(userId);

        if (Status is not (
            LaboratoryCreationRequestStatus.Draft or
            LaboratoryCreationRequestStatus.ChangesRequested))
        {
            throw new InvalidOperationException(
                "Only draft or changes-requested requests can be submitted.");
        }

        Status = LaboratoryCreationRequestStatus.Submitted;
        SubmittedAtUtc = DateTime.UtcNow;
        ReviewerUserId = null;
        ReviewedAtUtc = null;
    }

    public void StartReview(string reviewerUserId)
    {
        if (Status != LaboratoryCreationRequestStatus.Submitted)
        {
            throw new InvalidOperationException(
                "Only submitted requests can enter review.");
        }

        ReviewerUserId = NormalizeRequired(
            reviewerUserId,
            nameof(reviewerUserId));

        Status = LaboratoryCreationRequestStatus.UnderReview;
    }

    public void RequestChanges(string reviewerUserId, string comment)
    {
        EnsureReviewer(reviewerUserId);

        if (Status != LaboratoryCreationRequestStatus.UnderReview)
        {
            throw new InvalidOperationException(
                "Only requests under review can be returned for changes.");
        }

        EnsureRequiredComment(comment);

        Status = LaboratoryCreationRequestStatus.ChangesRequested;
        ReviewedAtUtc = DateTime.UtcNow;
    }

    public void Approve(string reviewerUserId)
    {
        EnsureReviewer(reviewerUserId);

        if (Status != LaboratoryCreationRequestStatus.UnderReview)
        {
            throw new InvalidOperationException(
                "Only requests under review can be approved.");
        }

        Status = LaboratoryCreationRequestStatus.Approved;
        ReviewedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string reviewerUserId, string reason)
    {
        EnsureReviewer(reviewerUserId);

        if (Status != LaboratoryCreationRequestStatus.UnderReview)
        {
            throw new InvalidOperationException(
                "Only requests under review can be rejected.");
        }

        EnsureRequiredComment(reason);

        Status = LaboratoryCreationRequestStatus.Rejected;
        ReviewedAtUtc = DateTime.UtcNow;
    }

    public void Cancel(string userId)
    {
        EnsureOwner(userId);

        if (Status is not (
            LaboratoryCreationRequestStatus.Draft or
            LaboratoryCreationRequestStatus.Submitted))
        {
            throw new InvalidOperationException(
                "This request can no longer be cancelled.");
        }

        Status = LaboratoryCreationRequestStatus.Cancelled;
    }

    public void SetLimsLaboratoryId(Guid laboratoryId)
    {
        if (Status != LaboratoryCreationRequestStatus.Approved)
        {
            throw new InvalidOperationException(
                "Only approved requests can be linked to a LIMS laboratory.");
        }

        if (laboratoryId == Guid.Empty)
            throw new ArgumentException(
                "LIMS laboratory ID is required.",
                nameof(laboratoryId));

        if (LimsLaboratoryId.HasValue)
            throw new InvalidOperationException(
                "This request is already linked to a LIMS laboratory.");

        LimsLaboratoryId = laboratoryId;
    }

    private void SetDetails(
        string name,
        string code,
        string? description)
    {
        name = NormalizeRequired(name, nameof(name));
        code = NormalizeRequired(code, nameof(code));

        if (name.Length > 150)
            throw new ArgumentException("Name cannot exceed 150 characters.", nameof(name));

        if (code.Length > 30)
            throw new ArgumentException("Code cannot exceed 30 characters.", nameof(code));

        if (code.Any(c =>
            !char.IsAsciiLetterOrDigit(c) && c != '-' && c != '_'))
        {
            throw new ArgumentException(
                "Code can only contain English letters, digits, hyphens and underscores.",
                nameof(code));
        }

        if (description?.Length > 1000)
            throw new ArgumentException(
                "Description cannot exceed 1000 characters.",
                nameof(description));

        Name = name;
        Code = code;
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }

    private void EnsureOwner(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId) ||
            !string.Equals(
                RequestedByUserId,
                userId.Trim(),
                StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException(
                "Only the request owner can perform this operation.");
        }
    }

    private void EnsureReviewer(string reviewerUserId)
    {
        if (string.IsNullOrWhiteSpace(reviewerUserId) ||
            !string.Equals(
                ReviewerUserId,
                reviewerUserId.Trim(),
                StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException(
                "Only the assigned reviewer can perform this operation.");
        }
    }

    private static void EnsureRequiredComment(string comment)
    {
        if (string.IsNullOrWhiteSpace(comment))
            throw new ArgumentException(
                "A comment or reason is required.",
                nameof(comment));

        if (comment.Trim().Length > 2000)
            throw new ArgumentException(
                "Comment cannot exceed 2000 characters.",
                nameof(comment));
    }

    private static string NormalizeRequired(
        string value,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Value is required.",
                parameterName);

        return value.Trim();
    }
}
