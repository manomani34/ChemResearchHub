
namespace ChemResearchHub.Application.LaboratoryCreationRequests.Exceptions;

public sealed class LaboratoryRequestConcurrencyException : Exception
{
    public LaboratoryRequestConcurrencyException()
        : base(
            "This laboratory request was modified by another user. " +
            "Please reload the request and try again.")
    {
    }
}
