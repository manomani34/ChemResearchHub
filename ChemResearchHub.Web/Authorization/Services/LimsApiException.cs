
namespace ChemResearchHub.Web.Authorization.Services;

public sealed class LimsApiException : Exception
{
    public int StatusCode { get; }

    public LimsApiException(int statusCode)
        : base($"LIMS API returned HTTP {statusCode}.")
    {
        StatusCode = statusCode;
    }
}
