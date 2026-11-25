
namespace ChemResearchHub.Web.Authorization.Services;

public interface ILimsTokenService
{
    Task<LimsAccessToken> CreateTokenAsync(
        CancellationToken cancellationToken = default);
}

public sealed record LimsAccessToken(
    string AccessToken,
    DateTime ExpiresAtUtc);
