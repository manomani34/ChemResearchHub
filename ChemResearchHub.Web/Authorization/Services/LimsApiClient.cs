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


    // =========================================================
    // Sample Requests - Queries
    // =========================================================

    public async Task<IReadOnlyCollection<SampleRequestViewModel>>
        GetSampleRequestsByRequesterAsync(
            string userId,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException(
                "User identifier is required.",
                nameof(userId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/sample-requests/by-requester/{Uri.EscapeDataString(userId)}");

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
            return await response.Content.ReadFromJsonAsync<
                IReadOnlyCollection<SampleRequestViewModel>>(
                cancellationToken: cancellationToken) ?? [];
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "LIMS API returned an invalid sample requests response.");
        }
    }

    public async Task<IReadOnlyCollection<SampleRequestViewModel>>
        GetSampleRequestsByLaboratoryAsync(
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
            $"api/v1/sample-requests/by-laboratory/{laboratoryId}");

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
            return await response.Content.ReadFromJsonAsync<
                IReadOnlyCollection<SampleRequestViewModel>>(
                cancellationToken: cancellationToken) ?? [];
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "LIMS API returned an invalid sample requests response.");
        }
    }

    public async Task<IReadOnlyCollection<SampleRequestViewModel>>
        GetPendingSampleRequestsAsync(
            CancellationToken cancellationToken = default)
    {
        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/v1/sample-requests/pending-review");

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
            return await response.Content.ReadFromJsonAsync<
                IReadOnlyCollection<SampleRequestViewModel>>(
                cancellationToken: cancellationToken) ?? [];
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "LIMS API returned an invalid pending sample requests response.");
        }
    }

    public async Task<SampleRequestViewModel?> GetSampleRequestDetailsAsync(
        Guid requestId,
        CancellationToken cancellationToken = default)
    {
        if (requestId == Guid.Empty)
            throw new ArgumentException(
                "Sample request identifier is required.",
                nameof(requestId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/sample-requests/{requestId}");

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
                SampleRequestViewModel>(
                cancellationToken: cancellationToken);
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "LIMS API returned an invalid sample request response.");
        }
    }

    // =========================================================
    // Sample Requests - Commands
    // =========================================================

    public Task CreateSampleRequestAsync(
        CreateSampleRequestViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            "api/v1/sample-requests",
            model,
            cancellationToken);
    }

    public Task UpdateSampleRequestAsync(
        Guid requestId,
        UpdateSampleRequestViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (requestId == Guid.Empty)
            throw new ArgumentException(
                "Sample request identifier is required.",
                nameof(requestId));

        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Put,
            $"api/v1/sample-requests/{requestId}",
            model,
            cancellationToken);
    }

    public Task SubmitSampleRequestAsync(
        Guid requestId,
        CancellationToken cancellationToken = default)
    {
        if (requestId == Guid.Empty)
            throw new ArgumentException(
                "Sample request identifier is required.",
                nameof(requestId));

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/sample-requests/{requestId}/submit",
            null,
            cancellationToken);
    }

    public Task StartSampleRequestReviewAsync(
        Guid requestId,
        CancellationToken cancellationToken = default)
    {
        if (requestId == Guid.Empty)
            throw new ArgumentException(
                "Sample request identifier is required.",
                nameof(requestId));

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/sample-requests/{requestId}/start-review",
            null,
            cancellationToken);
    }

    public Task ApproveSampleRequestAsync(
        Guid requestId,
        ApproveSampleRequestViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (requestId == Guid.Empty)
            throw new ArgumentException(
                "Sample request identifier is required.",
                nameof(requestId));

        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/sample-requests/{requestId}/approve",
            model,
            cancellationToken);
    }

    public Task RejectSampleRequestAsync(
        Guid requestId,
        RejectSampleRequestViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (requestId == Guid.Empty)
            throw new ArgumentException(
                "Sample request identifier is required.",
                nameof(requestId));

        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/sample-requests/{requestId}/reject",
            model,
            cancellationToken);
    }

    public Task CancelSampleRequestAsync(
        Guid requestId,
        CancelSampleRequestViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (requestId == Guid.Empty)
            throw new ArgumentException(
                "Sample request identifier is required.",
                nameof(requestId));

        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/sample-requests/{requestId}/cancel",
            model,
            cancellationToken);
    }

    public Task FulfillSampleRequestAsync(
        Guid requestId,
        Guid sampleId,
        CancellationToken cancellationToken = default)
    {
        if (requestId == Guid.Empty)
            throw new ArgumentException(
                "Sample request identifier is required.",
                nameof(requestId));

        if (sampleId == Guid.Empty)
            throw new ArgumentException(
                "Sample identifier is required.",
                nameof(sampleId));

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/sample-requests/{requestId}/fulfill?sampleId={sampleId}",
            null,
            cancellationToken);
    }


    public async Task<IReadOnlyCollection<InstrumentViewModel>>
    GetInstrumentsByLaboratoryAsync(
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
            $"api/v1/instruments/by-laboratory/{laboratoryId}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<
            List<InstrumentViewModel>>(
            cancellationToken: cancellationToken);

        return result ?? [];
    }

    public async Task<IReadOnlyCollection<ResultViewModel>>
        GetResultsByLaboratoryAsync(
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
            $"api/v1/results/by-laboratory/{laboratoryId}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<
            List<ResultViewModel>>(
            cancellationToken: cancellationToken);

        return result ?? [];
    }

    public async Task<ResultDetailsViewModel?> GetResultDetailsAsync(
        Guid resultId,
        CancellationToken cancellationToken = default)
    {
        if (resultId == Guid.Empty)
            throw new ArgumentException(
                "Result identifier is required.",
                nameof(resultId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/results/{resultId}");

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

        return await response.Content.ReadFromJsonAsync<
            ResultDetailsViewModel>(
            cancellationToken: cancellationToken);
    }

    public Task CreateResultAsync(
    CreateResultViewModel model,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            "api/v1/results",
            new
            {
                model.LaboratoryId,
                model.ExperimentId,
                model.SampleId,
                model.InstrumentId,
                model.ResultCode,
                model.Title,
                model.Description
            },
            cancellationToken);
    }

    public Task UpdateResultAsync(
        Guid resultId,
        UpdateResultViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Put,
            $"api/v1/results/{resultId}",
            new
            {
                model.Title,
                model.Description,
                model.InstrumentId
            },
            cancellationToken);
    }

    public Task AddResultEntryAsync(
        Guid resultId,
        ResultEntryInputViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/results/{resultId}/entries",
            new
            {
                model.ParameterName,
                model.ValueType,
                model.Value,
                model.NumericValue,
                model.Unit,
                model.Uncertainty,
                model.Method,
                model.Notes
            },
            cancellationToken);
    }

    public Task UpdateResultEntryAsync(
        Guid resultId,
        Guid entryId,
        ResultEntryInputViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Put,
            $"api/v1/results/{resultId}/entries/{entryId}",
            new
            {
                model.ParameterName,
                model.ValueType,
                model.Value,
                model.NumericValue,
                model.Unit,
                model.Uncertainty,
                model.Method,
                model.Notes
            },
            cancellationToken);
    }

    public Task RemoveResultEntryAsync(
        Guid resultId,
        Guid entryId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Delete,
            $"api/v1/results/{resultId}/entries/{entryId}",
            null,
            cancellationToken);
    }

    public Task SubmitResultAsync(
    Guid resultId,
    CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/results/{resultId}/submit",
            null,
            cancellationToken);
    }

    public Task StartResultReviewAsync(
        Guid resultId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/results/{resultId}/start-review",
            null,
            cancellationToken);
    }

    public Task ApproveResultAsync(
        Guid resultId,
        ApproveResultViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/results/{resultId}/approve",
            new
            {
                model.Comments
            },
            cancellationToken);
    }

    public Task RejectResultAsync(
        Guid resultId,
        RejectResultViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/results/{resultId}/reject",
            new
            {
                model.Reason
            },
            cancellationToken);
    }

    public Task ReturnResultToDraftAsync(
        Guid resultId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/results/{resultId}/return-to-draft",
            null,
            cancellationToken);
    }

    public Task ArchiveResultAsync(
        Guid resultId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/results/{resultId}/archive",
            null,
            cancellationToken);
    }

    public async Task<IReadOnlyCollection<ExperimentViewModel>>
    GetExperimentsByLaboratoryAsync(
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
            $"api/v1/experiments/by-laboratory/{laboratoryId}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<
            List<ExperimentViewModel>>(
            cancellationToken: cancellationToken);

        return result ?? [];
    }

    public async Task<ExperimentViewModel?> GetExperimentDetailsAsync(
        Guid experimentId,
        CancellationToken cancellationToken = default)
    {
        if (experimentId == Guid.Empty)
            throw new ArgumentException(
                "Experiment identifier is required.",
                nameof(experimentId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/experiments/{experimentId}");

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

        return await response.Content.ReadFromJsonAsync<ExperimentViewModel>(
            cancellationToken: cancellationToken);
    }

    public Task CreateExperimentAsync(
    CreateExperimentViewModel model,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            "api/v1/experiments",
            new
            {
                model.LaboratoryId,
                model.SampleId,
                model.ExperimentCode,
                model.Title,
                model.Description
            },
            cancellationToken);
    }

    public Task UpdateExperimentAsync(
        Guid experimentId,
        UpdateExperimentViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Put,
            $"api/v1/experiments/{experimentId}",
            new
            {
                model.Title,
                model.Description
            },
            cancellationToken);
    }

    public Task AssignExperimentAsync(
        Guid experimentId,
        AssignExperimentViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/experiments/{experimentId}/assign",
            new
            {
                model.UserId
            },
            cancellationToken);
    }

    public Task UnassignExperimentAsync(
        Guid experimentId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Delete,
            $"api/v1/experiments/{experimentId}/assignment",
            null,
            cancellationToken);
    }

    public Task StartExperimentAsync(
        Guid experimentId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/experiments/{experimentId}/start",
            null,
            cancellationToken);
    }

    public Task CompleteExperimentAsync(
        Guid experimentId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/experiments/{experimentId}/complete",
            null,
            cancellationToken);
    }

    public Task CancelExperimentAsync(
        Guid experimentId,
        CancelExperimentViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/experiments/{experimentId}/cancel",
            new
            {
                model.Reason
            },
            cancellationToken);
    }

    public Task ArchiveExperimentAsync(
        Guid experimentId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/experiments/{experimentId}/archive",
            null,
            cancellationToken);
    }

    public async Task<IReadOnlyCollection<SampleViewModel>>
    GetSamplesByLaboratoryAsync(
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
            $"api/v1/samples/by-laboratory/{laboratoryId}");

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
            return await response.Content.ReadFromJsonAsync<
                IReadOnlyCollection<SampleViewModel>>(
                cancellationToken: cancellationToken) ?? [];
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "LIMS API returned an invalid samples response.");
        }
    }

    public async Task<SampleViewModel?> GetSampleDetailsAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default)
    {
        if (sampleId == Guid.Empty)
            throw new ArgumentException(
                "Sample identifier is required.",
                nameof(sampleId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/samples/{sampleId}");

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
            return await response.Content.ReadFromJsonAsync<SampleViewModel>(
                cancellationToken: cancellationToken);
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "LIMS API returned an invalid sample details response.");
        }
    }

    public async Task RegisterSampleAsync(
        RegisterSampleViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (model.LaboratoryId == Guid.Empty)
            throw new ArgumentException(
                "Laboratory identifier is required.",
                nameof(model));

        if (model.Type is not (1 or 2 or 3 or 4 or 5 or 6 or 99))
            throw new ArgumentOutOfRangeException(
                nameof(model.Type),
                "Invalid sample type.");

        if (model.Priority is < 1 or > 4)
            throw new ArgumentOutOfRangeException(
                nameof(model.Priority),
                "Invalid sample priority.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            "api/v1/samples",
            new
            {
                model.LaboratoryId,
                model.SampleCode,
                model.Name,
                model.Description,
                model.Type,
                model.Priority,
                model.Source,
                RegisteredByUserId = string.Empty
            },
            cancellationToken);
    }

    public async Task UpdateSampleAsync(
        Guid sampleId,
        UpdateSampleViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        await SendSampleCommandAsync(
            HttpMethod.Put,
            $"api/v1/samples/{sampleId}",
            new
            {
                model.Name,
                model.Description,
                model.Source
            },
            cancellationToken);
    }

    public Task ReceiveSampleAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/samples/{sampleId}/receive",
            null,
            cancellationToken);
    }

    public Task StartSamplePreparationAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/samples/{sampleId}/preparation",
            null,
            cancellationToken);
    }

    public Task MarkSampleReadyForAnalysisAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/samples/{sampleId}/ready-for-analysis",
            null,
            cancellationToken);
    }

    public Task StartSampleAnalysisAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/samples/{sampleId}/analysis/start",
            null,
            cancellationToken);
    }

    public Task CompleteSampleAnalysisAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/samples/{sampleId}/analysis/complete",
            null,
            cancellationToken);
    }

    public async Task RejectSampleAsync(
        Guid sampleId,
        RejectSampleViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/samples/{sampleId}/reject",
            new
            {
                model.Reason
            },
            cancellationToken);
    }

    public async Task AssignSampleAsync(
        Guid sampleId,
        AssignSampleViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/samples/{sampleId}/assign",
            new
            {
                model.UserId
            },
            cancellationToken);
    }

    public Task UnassignSampleAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Delete,
            $"api/v1/samples/{sampleId}/assignment",
            null,
            cancellationToken);
    }

    public Task ArchiveSampleAsync(
        Guid sampleId,
        CancellationToken cancellationToken = default)
    {
        return SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/samples/{sampleId}/archive",
            null,
            cancellationToken);
    }


    public async Task<InstrumentDetailsViewModel?> GetInstrumentDetailsAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default)
    {
        if (instrumentId == Guid.Empty)
            throw new ArgumentException(
                "Instrument identifier is required.",
                nameof(instrumentId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/instruments/{instrumentId}");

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
            return await response.Content.ReadFromJsonAsync<InstrumentDetailsViewModel>(
                cancellationToken: cancellationToken);
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "LIMS API returned an invalid instrument details response.");
        }
    }

    public async Task RegisterInstrumentAsync(
        RegisterInstrumentViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (model.LaboratoryId == Guid.Empty)
            throw new ArgumentException("Laboratory identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            "api/v1/instruments",
            new
            {
                model.LaboratoryId,
                InstrumentCode = model.InstrumentCode.Trim(),
                Name = model.Name.Trim(),
                model.Type,
                model.Manufacturer,
                model.Model,
                model.SerialNumber,
                model.Location,
                model.Description
            },
            cancellationToken);
    }

    public async Task UpdateInstrumentAsync(
        Guid instrumentId,
        UpdateInstrumentViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (instrumentId == Guid.Empty)
            throw new ArgumentException("Instrument identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Put,
            $"api/v1/instruments/{instrumentId}",
            new
            {
                Name = model.Name.Trim(),
                model.Type,
                model.Manufacturer,
                model.Model,
                model.SerialNumber,
                model.Location,
                model.Description
            },
            cancellationToken);
    }

    public async Task MarkInstrumentInUseAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default)
    {
        await SendInstrumentStatusCommandAsync(
            instrumentId,
            "use",
            cancellationToken);
    }

    public async Task MarkInstrumentAvailableAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default)
    {
        await SendInstrumentStatusCommandAsync(
            instrumentId,
            "available",
            cancellationToken);
    }

    public async Task ScheduleInstrumentMaintenanceAsync(
        Guid instrumentId,
        ScheduleInstrumentMaintenanceViewModel model,
        string scheduledByUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (instrumentId == Guid.Empty)
            throw new ArgumentException("Instrument identifier is required.");

        if (string.IsNullOrWhiteSpace(scheduledByUserId))
            throw new ArgumentException("Scheduled by user identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/instruments/{instrumentId}/maintenance",
            new
            {
                model.Type,
                model.Description,
                model.ScheduledAt,
                ScheduledByUserId = scheduledByUserId
            },
            cancellationToken);
    }

    public async Task CompleteInstrumentMaintenanceAsync(
        Guid instrumentId,
        Guid maintenanceId,
        CompleteInstrumentMaintenanceViewModel model,
        string completedByUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (instrumentId == Guid.Empty || maintenanceId == Guid.Empty)
            throw new ArgumentException("Instrument and maintenance identifiers are required.");

        if (string.IsNullOrWhiteSpace(completedByUserId))
            throw new ArgumentException("Completed by user identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/instruments/{instrumentId}/maintenance/{maintenanceId}/complete",
            new
            {
                CompletedByUserId = completedByUserId,
                model.CompletionNotes
            },
            cancellationToken);
    }

    public async Task MarkInstrumentOutOfServiceAsync(
        Guid instrumentId,
        MarkInstrumentOutOfServiceViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (instrumentId == Guid.Empty)
            throw new ArgumentException("Instrument identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/instruments/{instrumentId}/out-of-service",
            new { model.Reason },
            cancellationToken);
    }

    public async Task RestoreInstrumentServiceAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default)
    {
        await SendInstrumentStatusCommandAsync(
            instrumentId,
            "restore-service",
            cancellationToken);
    }

    public async Task RetireInstrumentAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default)
    {
        await SendInstrumentStatusCommandAsync(
            instrumentId,
            "retire",
            cancellationToken);
    }

    private async Task SendInstrumentStatusCommandAsync(
        Guid instrumentId,
        string action,
        CancellationToken cancellationToken)
    {
        if (instrumentId == Guid.Empty)
            throw new ArgumentException("Instrument identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/instruments/{instrumentId}/{action}",
            null,
            cancellationToken);
    }


    private async Task SendSampleCommandAsync(
        HttpMethod method,
        string requestUri,
        object? content,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(requestUri))
            throw new ArgumentException(
                "Request URI is required.",
                nameof(requestUri));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(method, requestUri);

        if (content is not null)
            request.Content = JsonContent.Create(content);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);
    }

    public async Task ChangeLaboratoryStatusAsync(
    Guid laboratoryId,
    ChangeLaboratoryStatusViewModel model,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (laboratoryId == Guid.Empty)
            throw new ArgumentException(
                "Laboratory identifier is required.",
                nameof(laboratoryId));

        if (model.Status is < 1 or > 2)
            throw new ArgumentOutOfRangeException(
                nameof(model.Status),
                "Invalid laboratory status.");

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Patch,
            $"api/v1/laboratories/{laboratoryId}/status")
        {
            Content = JsonContent.Create(new
            {
                model.Status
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

    public async Task<IReadOnlyCollection<LaboratoryListItemViewModel>>
    GetMyLaboratoriesAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException(
                "User identifier is required.",
                nameof(userId));
        }

        var token = await _tokenService.CreateTokenAsync(
            cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/laboratories/by-user/{Uri.EscapeDataString(userId)}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new LimsApiException(
                (int)response.StatusCode);
        }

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
                model.Description,
                model.InitialManagerUserId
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

    // =========================================================
    // Inventory - Queries
    // =========================================================

    public async Task<IReadOnlyCollection<InventoryItemViewModel>>
        GetInventoryByLaboratoryAsync(
            Guid laboratoryId,
            string? status = null,
            string? type = null,
            int pageNumber = 1,
            int pageSize = 50,
            CancellationToken cancellationToken = default)
    {
        if (laboratoryId == Guid.Empty)
            throw new ArgumentException(
                "Laboratory identifier is required.",
                nameof(laboratoryId));

        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber));

        if (pageSize < 1 || pageSize > 200)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        var queryParameters = new List<string>
        {
            $"pageNumber={pageNumber}",
            $"pageSize={pageSize}"
        };

        if (!string.IsNullOrWhiteSpace(status))
            queryParameters.Add(
                $"status={Uri.EscapeDataString(status.Trim())}");

        if (!string.IsNullOrWhiteSpace(type))
            queryParameters.Add(
                $"type={Uri.EscapeDataString(type.Trim())}");

        var requestUri =
            $"api/v1/inventory/by-laboratory/{laboratoryId}" +
            $"?{string.Join("&", queryParameters)}";

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            requestUri);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<
            List<InventoryItemViewModel>>(
            cancellationToken: cancellationToken);

        return result ?? [];
    }

    public async Task<InventoryDetailsViewModel?>
        GetInventoryItemDetailsAsync(
            Guid inventoryItemId,
            CancellationToken cancellationToken = default)
    {
        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException(
                "Inventory item identifier is required.",
                nameof(inventoryItemId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/inventory/{inventoryItemId}");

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

        return await response.Content.ReadFromJsonAsync<
            InventoryDetailsViewModel>(
            cancellationToken: cancellationToken);
    }

    // =========================================================
    // Inventory - Commands
    // =========================================================

    public async Task CreateInventoryItemAsync(
        CreateInventoryItemViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (model.LaboratoryId == Guid.Empty)
            throw new ArgumentException("Laboratory identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            "api/v1/inventory",
            new
            {
                model.LaboratoryId,
                ItemCode = model.ItemCode.Trim(),
                Name = model.Name.Trim(),
                model.Description,
                model.Type,
                model.CasNumber,
                model.ChemicalFormula,
                model.MolecularWeight,
                model.HazardClassification,
                model.SafetyDataSheetReference,
                model.DefaultUnit,
                model.MinimumStockLevel
            },
            cancellationToken);
    }

    public async Task UpdateInventoryItemAsync(
        Guid inventoryItemId,
        UpdateInventoryItemViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Put,
            $"api/v1/inventory/{inventoryItemId}",
            new
            {
                Name = model.Name.Trim(),
                model.Description,
                model.Type,
                model.CasNumber,
                model.ChemicalFormula,
                model.MolecularWeight,
                model.HazardClassification,
                model.SafetyDataSheetReference,
                model.DefaultUnit,
                model.MinimumStockLevel
            },
            cancellationToken);
    }

    public async Task ReceiveInventoryStockAsync(
        Guid inventoryItemId,
        ReceiveInventoryStockViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/inventory/{inventoryItemId}/lots",
            new
            {
                LotNumber = model.LotNumber.Trim(),
                model.Supplier,
                model.Manufacturer,
                model.Quantity,
                model.Unit,
                model.MinimumStockLevel,
                model.ManufactureDate,
                model.ExpiryDate,
                model.StorageLocation,
                model.StorageConditions,
                model.CertificateOfAnalysisNumber,
                model.ReferenceNumber,
                model.Notes
            },
            cancellationToken);
    }

    public async Task ConsumeInventoryStockAsync(
        Guid inventoryItemId,
        ConsumeInventoryStockViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item identifier is required.");

        if (model.LotId == Guid.Empty)
            throw new ArgumentException("Lot identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/inventory/{inventoryItemId}/lots/consume",
            new
            {
                model.LotId,
                model.Quantity,
                model.ExperimentId,
                model.Notes
            },
            cancellationToken);
    }

    public async Task AdjustInventoryStockAsync(
        Guid inventoryItemId,
        AdjustInventoryStockViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item identifier is required.");

        if (model.LotId == Guid.Empty)
            throw new ArgumentException("Lot identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/inventory/{inventoryItemId}/lots/adjust",
            new
            {
                model.LotId,
                model.Quantity,
                model.Increase,
                model.Reason
            },
            cancellationToken);
    }

    public async Task QuarantineInventoryLotAsync(
        Guid inventoryItemId,
        Guid lotId,
        CancellationToken cancellationToken = default)
    {
        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item identifier is required.");

        if (lotId == Guid.Empty)
            throw new ArgumentException("Lot identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/inventory/{inventoryItemId}/lots/quarantine?lotId={lotId}",
            null,
            cancellationToken);
    }

    public async Task ReleaseInventoryLotAsync(
        Guid inventoryItemId,
        Guid lotId,
        CancellationToken cancellationToken = default)
    {
        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item identifier is required.");

        if (lotId == Guid.Empty)
            throw new ArgumentException("Lot identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/inventory/{inventoryItemId}/lots/release?lotId={lotId}",
            null,
            cancellationToken);
    }

    public async Task DisposeInventoryLotAsync(
        Guid inventoryItemId,
        DisposeInventoryLotViewModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item identifier is required.");

        if (model.LotId == Guid.Empty)
            throw new ArgumentException("Lot identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/inventory/{inventoryItemId}/lots/dispose",
            new
            {
                model.LotId,
                model.Reason
            },
            cancellationToken);
    }

    public async Task DeactivateInventoryItemAsync(
        Guid inventoryItemId,
        CancellationToken cancellationToken = default)
    {
        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/inventory/{inventoryItemId}/deactivate",
            null,
            cancellationToken);
    }

    public async Task ReactivateInventoryItemAsync(
        Guid inventoryItemId,
        CancellationToken cancellationToken = default)
    {
        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/inventory/{inventoryItemId}/reactivate",
            null,
            cancellationToken);
    }

    public async Task DiscontinueInventoryItemAsync(
        Guid inventoryItemId,
        CancellationToken cancellationToken = default)
    {
        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item identifier is required.");

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/inventory/{inventoryItemId}/discontinue",
            null,
            cancellationToken);
    }


    // =========================================================
    // Protocols - Queries
    // =========================================================

    public async Task<IReadOnlyCollection<ProtocolViewModel>>
        GetProtocolsByLaboratoryAsync(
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
            $"api/v1/protocols/by-laboratory/{laboratoryId}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<
            List<ProtocolViewModel>>(
            cancellationToken: cancellationToken);

        return result ?? [];
    }


    public async Task<ProtocolDetailsViewModel?> GetProtocolDetailsAsync(
        Guid protocolId,
        CancellationToken cancellationToken = default)
    {
        if (protocolId == Guid.Empty)
            throw new ArgumentException(
                "Protocol identifier is required.",
                nameof(protocolId));

        var token = await _tokenService.CreateTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/protocols/{protocolId}");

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

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(
            cancellationToken: cancellationToken);

        var jsonOptions = new JsonSerializerOptions(
            JsonSerializerDefaults.Web);

        var protocol = json.Deserialize<ProtocolViewModel>(jsonOptions);

        if (protocol is null)
            throw new JsonException("Invalid protocol details response.");

        var steps = json.TryGetProperty("steps", out var stepsElement)
            ? stepsElement.Deserialize<List<ProtocolStepViewModel>>(jsonOptions)
            : [];

        return new ProtocolDetailsViewModel
        {
            Protocol = protocol,
            Steps = steps ?? []
        };
    }


    // =========================================================
    // Protocols - Commands
    // =========================================================

    public async Task<Guid> CreateProtocolAsync(
    CreateProtocolViewModel model,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        var content = new
        {
            model.LaboratoryId,
            ProtocolCode = model.ProtocolCode.Trim(),
            Name = model.Name.Trim(),
            Description = model.Description?.Trim(),
            Version = model.Version.Trim()
        };

        return await SendGuidCommandAsync(
            HttpMethod.Post,
            "api/v1/protocols",
            content,
            cancellationToken);
    }

    public async Task UpdateProtocolAsync(
        Guid protocolId,
        UpdateProtocolViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (protocolId == Guid.Empty)
            throw new ArgumentException(
                "Protocol identifier is required.",
                nameof(protocolId));

        ArgumentNullException.ThrowIfNull(model);

        var content = new
        {
            Name = model.Name.Trim(),
            Description = model.Description?.Trim(),
            Version = model.Version.Trim()
        };

        await SendSampleCommandAsync(
            HttpMethod.Put,
            $"api/v1/protocols/{protocolId}",
            content,
            cancellationToken);
    }

    public async Task<Guid> AddProtocolStepAsync(
        Guid protocolId,
        ProtocolStepInputViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (protocolId == Guid.Empty)
            throw new ArgumentException(
                "Protocol identifier is required.",
                nameof(protocolId));

        ArgumentNullException.ThrowIfNull(model);

        var content = new
        {
            model.Sequence,
            Title = model.Title.Trim(),
            Instruction = model.Instruction.Trim(),
            Type = model.Type,
            model.IsRequired,
            model.TargetValue,
            TargetUnit = model.TargetUnit?.Trim(),
            model.MinimumValue,
            model.MaximumValue,
            Notes = model.Notes?.Trim()
        };

        return await SendGuidCommandAsync(
            HttpMethod.Post,
            $"api/v1/protocols/{protocolId}/steps",
            content,
            cancellationToken);
    }

    public async Task UpdateProtocolStepAsync(
        Guid protocolId,
        Guid stepId,
        ProtocolStepInputViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (protocolId == Guid.Empty)
            throw new ArgumentException(
                "Protocol identifier is required.",
                nameof(protocolId));

        if (stepId == Guid.Empty)
            throw new ArgumentException(
                "Protocol step identifier is required.",
                nameof(stepId));

        ArgumentNullException.ThrowIfNull(model);

        var content = new
        {
            model.Sequence,
            Title = model.Title.Trim(),
            Instruction = model.Instruction.Trim(),
            Type = model.Type,
            model.IsRequired,
            model.TargetValue,
            TargetUnit = model.TargetUnit?.Trim(),
            model.MinimumValue,
            model.MaximumValue,
            Notes = model.Notes?.Trim()
        };

        await SendSampleCommandAsync(
            HttpMethod.Put,
            $"api/v1/protocols/{protocolId}/steps/{stepId}",
            content,
            cancellationToken);
    }

    public async Task RemoveProtocolStepAsync(
        Guid protocolId,
        Guid stepId,
        CancellationToken cancellationToken = default)
    {
        if (protocolId == Guid.Empty)
            throw new ArgumentException(
                "Protocol identifier is required.",
                nameof(protocolId));

        if (stepId == Guid.Empty)
            throw new ArgumentException(
                "Protocol step identifier is required.",
                nameof(stepId));

        await SendSampleCommandAsync(
            HttpMethod.Delete,
            $"api/v1/protocols/{protocolId}/steps/{stepId}",
            null,
            cancellationToken);
    }

    public async Task ActivateProtocolAsync(
        Guid protocolId,
        CancellationToken cancellationToken = default)
    {
        if (protocolId == Guid.Empty)
            throw new ArgumentException(
                "Protocol identifier is required.",
                nameof(protocolId));

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/protocols/{protocolId}/activate",
            null,
            cancellationToken);
    }

    public async Task DeprecateProtocolAsync(
        Guid protocolId,
        CancellationToken cancellationToken = default)
    {
        if (protocolId == Guid.Empty)
            throw new ArgumentException(
                "Protocol identifier is required.",
                nameof(protocolId));

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/protocols/{protocolId}/deprecate",
            null,
            cancellationToken);
    }

    public async Task ArchiveProtocolAsync(
        Guid protocolId,
        CancellationToken cancellationToken = default)
    {
        if (protocolId == Guid.Empty)
            throw new ArgumentException(
                "Protocol identifier is required.",
                nameof(protocolId));

        await SendSampleCommandAsync(
            HttpMethod.Post,
            $"api/v1/protocols/{protocolId}/archive",
            null,
            cancellationToken);
    }

    // =========================================================
    // Protocols - Response Helpers
    // =========================================================

    private async Task<Guid> SendGuidCommandAsync(
        HttpMethod method,
        string requestUri,
        object content,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(requestUri))
            throw new ArgumentException(
                "Request URI is required.",
                nameof(requestUri));

        var token = await _tokenService.CreateTokenAsync(
            cancellationToken);

        using var request = new HttpRequestMessage(method, requestUri)
        {
            Content = JsonContent.Create(content)
        };

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new LimsApiException((int)response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Guid>(
            cancellationToken: cancellationToken);

        if (result == Guid.Empty)
            throw new JsonException(
                "LIMS returned an empty identifier.");

        return result;
    }

}


