namespace ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;

public enum LaboratoryCreationRequestStatus
{
    Draft = 1,
    Submitted = 2,
    UnderReview = 3,
    ChangesRequested = 4,
    Approved = 5,
    Rejected = 6,
    Cancelled = 7
}
