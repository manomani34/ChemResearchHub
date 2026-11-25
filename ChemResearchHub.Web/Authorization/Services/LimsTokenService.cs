
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using ChemResearchHub.Infrastructure.Identity;
using ChemResearchHub.Web.Authorization.Permissions;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace ChemResearchHub.Web.Authorization.Services;

public sealed class LimsTokenService : ILimsTokenService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;

    public LimsTokenService(
        IHttpContextAccessor httpContextAccessor,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
    }

    public async Task<LimsAccessToken> CreateTokenAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var principal = _httpContextAccessor.HttpContext?.User;

        if (principal?.Identity?.IsAuthenticated != true)
        {
            throw new UnauthorizedAccessException(
                "An authenticated CRH user is required.");
        }

        var user = await _userManager.GetUserAsync(principal);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "The current user is not active or does not exist.");
        }

        var issuer = _configuration["LimsJwt:Issuer"];
        var audience = _configuration["LimsJwt:Audience"];
        var privateKeyPem = _configuration["LimsJwt:PrivateKeyPem"];

        if (string.IsNullOrWhiteSpace(issuer))
            throw new InvalidOperationException(
                "LimsJwt:Issuer is not configured.");

        if (string.IsNullOrWhiteSpace(audience))
            throw new InvalidOperationException(
                "LimsJwt:Audience is not configured.");

        if (string.IsNullOrWhiteSpace(privateKeyPem))
            throw new InvalidOperationException(
                "LimsJwt:PrivateKeyPem is not configured.");

        var lifetimeMinutes =
            _configuration.GetValue<int?>(
                "LimsJwt:LifetimeMinutes") ?? 5;

        if (lifetimeMinutes is < 1 or > 60)
        {
            throw new InvalidOperationException(
                "LimsJwt:LifetimeMinutes must be between 1 and 60.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        var roleNames = await _userManager.GetRolesAsync(user);

        var isAdmin = roleNames.Any(role =>
            string.Equals(
                role,
                "Admin",
                StringComparison.OrdinalIgnoreCase));

        var permissions = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        if (isAdmin)
        {
            foreach (var permission in PermissionCatalog.All)
            {
                if (permission.Name.StartsWith(
                        "Laboratory.",
                        StringComparison.OrdinalIgnoreCase))
                {
                    permissions.Add(permission.Name);
                }
            }
        }
        else
        {
            foreach (var roleName in roleNames)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var role =
                    await _roleManager.FindByNameAsync(roleName);

                if (role is null)
                    continue;

                var roleClaims =
                    await _roleManager.GetClaimsAsync(role);

                foreach (var claim in roleClaims)
                {
                    if (claim.Type != PermissionConstants.ClaimType)
                        continue;

                    if (claim.Value.StartsWith(
                            "Laboratory.",
                            StringComparison.OrdinalIgnoreCase) &&
                        PermissionCatalog.Exists(claim.Value))
                    {
                        permissions.Add(claim.Value);
                    }
                }
            }
        }

        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(lifetimeMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(
                JwtRegisteredClaimNames.Name,
                string.IsNullOrWhiteSpace(user.FullName)
                    ? user.UserName ?? user.Id
                    : user.FullName),
            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),
            new(
                JwtRegisteredClaimNames.Iat,
                new DateTimeOffset(now)
                    .ToUnixTimeSeconds()
                    .ToString(),
                ClaimValueTypes.Integer64)
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
        {
            claims.Add(
                new Claim(
                    JwtRegisteredClaimNames.Email,
                    user.Email));
        }

        foreach (var roleName in roleNames.Distinct(
                     StringComparer.OrdinalIgnoreCase))
        {
            claims.Add(new Claim("role", roleName));
        }

        foreach (var permission in permissions)
        {
            claims.Add(
                new Claim(
                    PermissionConstants.ClaimType,
                    permission));
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Export RSA parameters so the signing key does not depend
        // on the lifetime of the temporary RSA instance.
        RSAParameters rsaParameters;

        using (var rsa = RSA.Create())
        {
            rsa.ImportFromPem(privateKeyPem);
            rsaParameters = rsa.ExportParameters(true);
        }

        var signingKey = new RsaSecurityKey(rsaParameters);

        var signingCredentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.RsaSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: signingCredentials);

        var accessToken =
            new JwtSecurityTokenHandler().WriteToken(token);

        return new LimsAccessToken(
            accessToken,
            expiresAt);
    }
}
