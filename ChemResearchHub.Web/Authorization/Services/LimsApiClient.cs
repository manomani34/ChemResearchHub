using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ChemResearchHub.Web.Models.Lims;

namespace ChemResearchHub.Web.Authorization.Services;

public sealed class LimsApiClient : ILimsApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILimsTokenService _tokenService;

    public LimsApiClient(
        HttpClient httpClient,
        ILimsTokenService tokenService)
    {
        _httpClient = httpClient;
        _tokenService = tokenService;
    }

    public async Task<LaboratoryDetailsViewModel?> GetLaboratoryDetailsAsync(
        Guid laboratoryId,
        CancellationToken cancellationToken = default)
    {
        if (laboratoryId == Guid.Empty)
            throw new ArgumentException(
                "Laboratory identifier is required.",
                nameof(laboratoryId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/laboratories/{laboratoryId}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);

        try
        {
            return await response.Content.ReadFromJsonAsync<
                LaboratoryDetailsViewModel>(
                cancellationToken: cancellationToken);
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "LIMS API returned an invalid laboratory details response.");
        }
    }

    public async Task<IReadOnlyCollection<LaboratoryListItemViewModel>>
        GetLaboratoriesAsync(
            CancellationToken cancellationToken = default)
    {
        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/v1/laboratories");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);

        try
        {
            var laboratories =
                await response.Content.ReadFromJsonAsync<
                    List<LaboratoryListItemViewModel>>(
                    cancellationToken: cancellationToken);

            return laboratories ?? [];
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "LIMS API returned an invalid laboratory response.");
        }
    }

    public async Task CreateLaboratoryAsync(
        CreateLaboratoryViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "api/v1/laboratories")
        {
            Content = JsonContent.Create(new
            {
                model.Name,
                model.Code,
                model.Description
            })
        };

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);
    }

    public async Task UpdateLaboratoryAsync(
        Guid laboratoryId,
        EditLaboratoryViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (laboratoryId == Guid.Empty)
            throw new ArgumentException(
                "Laboratory identifier is required.",
                nameof(laboratoryId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Put,
            $"api/v1/laboratories/{laboratoryId}")
        {
            Content = JsonContent.Create(new
            {
                model.Name,
                model.Code,
                model.Description
            })
        };

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);
    }

    public async Task AddLaboratoryMemberAsync(
        Guid laboratoryId,
        AddLaboratoryMemberViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (laboratoryId == Guid.Empty)
            throw new ArgumentException(
                "Laboratory identifier is required.",
                nameof(laboratoryId));

        if (string.IsNullOrWhiteSpace(model.UserId))
            throw new ArgumentException(
                "User identifier is required.",
                nameof(model.UserId));

        if (model.Role is < 1 or > 4)
            throw new ArgumentOutOfRangeException(
                nameof(model.Role),
                "Invalid laboratory member role.");

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"api/v1/laboratories/{laboratoryId}/members")
        {
            Content = JsonContent.Create(new
            {
                UserId = model.UserId.Trim(),
                Role = model.Role
            })
        };

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);
    }

    public async Task ChangeLaboratoryMemberRoleAsync(
    Guid laboratoryId,
    string userId,
    ChangeLaboratoryMemberRoleViewModel model,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (laboratoryId == Guid.Empty)
            throw new ArgumentException(
                "Laboratory identifier is required.",
                nameof(laboratoryId));

        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException(
                "User identifier is required.",
                nameof(userId));

        if (model.Role is < 1 or > 4)
            throw new ArgumentOutOfRangeException(
                nameof(model.Role),
                "Invalid laboratory member role.");

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        var escapedUserId = Uri.EscapeDataString(userId.Trim());

        using var request = new HttpRequestMessage(
            HttpMethod.Patch,
            $"api/v1/laboratories/{laboratoryId}/members/{escapedUserId}/role")
        {
            Content = JsonContent.Create(new
            {
                model.Role
            })
        };

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);
    }

    public async Task RemoveLaboratoryMemberAsync(
        Guid laboratoryId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (laboratoryId == Guid.Empty)
            throw new ArgumentException(
                "Laboratory identifier is required.",
                nameof(laboratoryId));

        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException(
                "User identifier is required.",
                nameof(userId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        var escapedUserId = Uri.EscapeDataString(userId.Trim());

        using var request = new HttpRequestMessage(
            HttpMethod.Delete,
            $"api/v1/laboratories/{laboratoryId}/members/{escapedUserId}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);
    }
}