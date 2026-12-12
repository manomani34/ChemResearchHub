
using ChemResearchHub.Domain.Common;

namespace ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

public class LaboratoryRequestHistory : BaseEntity
{
    private LaboratoryRequestHistory()
    {
    }

    public LaboratoryRequestHistory(
        LaboratoryCreationRequest request,
        LaboratoryCreationRequestStatus? previousStatus,
        LaboratoryCreationRequestStatus newStatus,
        string performedByUserId,
        string? comment)
        : this(
            0,
            previousStatus,
            newStatus,
            performedByUserId,
            comment)
    {
        Request = request ?? throw new ArgumentNullException(nameof(request));
    }

    public LaboratoryRequestHistory(
        int requestId,
        LaboratoryCreationRequestStatus? previousStatus,
        LaboratoryCreationRequestStatus newStatus,
        string performedByUserId,
        string? comment)
    {
        if (requestId <= 0)
            throw new ArgumentException(
                "Request ID must be greater than zero.",
                nameof(requestId));

        Validate(performedByUserId, comment);

        RequestId = requestId;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        PerformedByUserId = performedByUserId.Trim();
        Comment = NormalizeComment(comment);
    }

    public int RequestId { get; private set; }

    public LaboratoryCreationRequest Request { get; private set; } = null!;

    public LaboratoryCreationRequestStatus? PreviousStatus { get; private set; }

    public LaboratoryCreationRequestStatus NewStatus { get; private set; }

    public string PerformedByUserId { get; private set; } = string.Empty;

    public string? Comment { get; private set; }

    private static void Validate(string performedByUserId, string? comment)
    {
        if (string.IsNullOrWhiteSpace(performedByUserId))
            throw new ArgumentException(
                "Performed by user is required.",
                nameof(performedByUserId));

        if (comment?.Trim().Length > 2000)
            throw new ArgumentException(
                "Comment cannot exceed 2000 characters.",
                nameof(comment));
    }

    private static string? NormalizeComment(string? comment)
        => string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
}
