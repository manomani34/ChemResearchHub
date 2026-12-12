
using ChemResearchHub.Infrastructure.Identity;
using ChemResearchHub.Web.Authorization.Permissions;
using ChemResearchHub.Web.Authorization.Services;
using ChemResearchHub.Web.Models.Lims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ChemResearchHub.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public sealed class RequestsController : Controller
{
    private const string PermissionPrefix = PermissionConstants.PolicyPrefix;

    private const string ViewPermission = "Laboratory.SampleRequests.View";
    private const string CreatePermission = "Laboratory.SampleRequests.Create";
    private const string EditPermission = "Laboratory.SampleRequests.Edit";
    private const string SubmitPermission = "Laboratory.SampleRequests.Submit";
    private const string ReviewPermission = "Laboratory.SampleRequests.Review";
    private const string ApprovePermission = "Laboratory.SampleRequests.Approve";
    private const string RejectPermission = "Laboratory.SampleRequests.Reject";
    private const string CancelPermission = "Laboratory.SampleRequests.Cancel";
    private const string FulfillPermission = "Laboratory.SampleRequests.Fulfill";

    private readonly ILimsApiClient _limsApiClient;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuthorizationService _authorizationService;
    private readonly ILogger<RequestsController> _logger;

    public RequestsController(
        ILimsApiClient limsApiClient,
        UserManager<ApplicationUser> userManager,
        IAuthorizationService authorizationService,
        ILogger<RequestsController> logger)
    {
        _limsApiClient = limsApiClient;
        _userManager = userManager;
        _authorizationService = authorizationService;
        _logger = logger;
    }

    // =========================================================
    // Index
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Index(
        Guid? laboratoryId,
        CancellationToken cancellationToken)
    {
        if (!await HasPermissionAsync(ViewPermission))
            return Forbid();

        var user = await _userManager.GetUserAsync(User);

        if (user is null)
            return Challenge();

        try
        {
            var laboratories =
                await _limsApiClient.GetLaboratoriesAsync(cancellationToken);

            var ownRequests =
                await _limsApiClient.GetSampleRequestsByRequesterAsync(
                    user.Id,
                    cancellationToken);

            var canReview = await HasPermissionAsync(ReviewPermission);

            IReadOnlyCollection<SampleRequestViewModel> pendingRequests = [];

            if (canReview)
            {
                pendingRequests =
                    await _limsApiClient.GetPendingSampleRequestsAsync(
                        cancellationToken);
            }

            var requests = ownRequests
                .Concat(pendingRequests)
                .GroupBy(x => x.Id)
                .Select(x => x.First())
                .ToList();

            if (laboratoryId.HasValue)
            {
                requests = requests
                    .Where(x => x.LaboratoryId == laboratoryId.Value)
                    .ToList();
            }

            var model = new SampleRequestsIndexViewModel
            {
                SelectedLaboratoryId = laboratoryId,
                ShowPendingReview = canReview,
                CanCreate = await HasPermissionAsync(CreatePermission),
                CanReview = canReview,
                Laboratories = laboratories,
                Requests = requests
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList()
            };

            return View(model);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to load sample requests for user {UserId}.",
                user.Id);

            TempData["ErrorMessage"] =
                "دریافت فهرست درخواست‌ها از سامانه LIMS با مشکل مواجه شد.";

            return View(new SampleRequestsIndexViewModel
            {
                SelectedLaboratoryId = laboratoryId,
                CanCreate = await HasPermissionAsync(CreatePermission),
                CanReview = await HasPermissionAsync(ReviewPermission)
            });
        }
    }

    // =========================================================
    // Create
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (!await HasPermissionAsync(CreatePermission))
            return Forbid();

        return View(new CreateSampleRequestViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateSampleRequestViewModel model,
        CancellationToken cancellationToken)
    {
        if (!await HasPermissionAsync(CreatePermission))
            return Forbid();

        ValidateSampleType(
            model.RequestedSampleType,
            nameof(CreateSampleRequestViewModel.RequestedSampleType));

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            NormalizeCreateModel(model);

            await _limsApiClient.CreateSampleRequestAsync(
                model,
                cancellationToken);

            TempData["SuccessMessage"] =
                "درخواست نمونه با موفقیت ثبت شد.";

            return RedirectToAction(nameof(Index));
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to create sample request.");

            TempData["ErrorMessage"] =
                "ثبت درخواست با مشکل مواجه شد. لطفاً دوباره تلاش کنید.";

            return View(model);
        }
    }

    // =========================================================
    // Details
    // =========================================================


    [HttpGet]
    public async Task<IActionResult> Details(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return BadRequest();

        if (!await HasPermissionAsync(ViewPermission))
            return Forbid();

        try
        {
            var request =
                await _limsApiClient.GetSampleRequestDetailsAsync(
                    id,
                    cancellationToken);

            if (request is null)
                return NotFound();

            if (!await CanAccessRequestAsync(request))
                return NotFound();

            var user = await _userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            var isOwner = IsOwner(request, user.Id);

            var canEdit = isOwner &&
                IsStatus(request.Status, "Draft") &&
                await HasPermissionAsync(EditPermission);

            var canSubmit = isOwner &&
                IsStatus(request.Status, "Draft") &&
                await HasPermissionAsync(SubmitPermission);

            var canStartReview =
                IsStatus(request.Status, "Submitted") &&
                await HasPermissionAsync(ReviewPermission);

            var canApprove =
                IsStatus(request.Status, "UnderReview") &&
                await HasPermissionAsync(ApprovePermission);

            var canReject =
                IsStatus(request.Status, "UnderReview") &&
                await HasPermissionAsync(RejectPermission);

            var canCancel = isOwner &&
                IsOneOf(
                    request.Status,
                    "Draft",
                    "Submitted",
                    "UnderReview") &&
                await HasPermissionAsync(CancelPermission);

            var canFulfill =
                IsStatus(request.Status, "Approved") &&
                await HasPermissionAsync(FulfillPermission);

            LaboratoryDetailsViewModel? laboratory = null;

            if (request.LaboratoryId.HasValue)
            {
                laboratory =
                    await _limsApiClient.GetLaboratoryDetailsAsync(
                        request.LaboratoryId.Value,
                        cancellationToken);
            }

            SampleViewModel? createdSample = null;

            if (request.CreatedSampleId.HasValue)
            {
                createdSample =
                    await _limsApiClient.GetSampleDetailsAsync(
                        request.CreatedSampleId.Value,
                        cancellationToken);
            }

            IReadOnlyCollection<LaboratoryListItemViewModel> laboratories =
                canApprove
                    ? await _limsApiClient.GetLaboratoriesAsync(
                        cancellationToken)
                    : [];

            IReadOnlyCollection<SampleViewModel> samples = [];

            if (canFulfill && request.LaboratoryId.HasValue)
            {
                samples =
                    await _limsApiClient.GetSamplesByLaboratoryAsync(
                        request.LaboratoryId.Value,
                        cancellationToken);
            }

            var model = new SampleRequestDetailsViewModel
            {
                Request = request,
                Laboratory = laboratory,
                CreatedSample = createdSample,
                Laboratories = laboratories,
                Samples = samples,
                CanEdit = canEdit,
                CanSubmit = canSubmit,
                CanStartReview = canStartReview,
                CanApprove = canApprove,
                CanReject = canReject,
                CanCancel = canCancel,
                CanFulfill = canFulfill
            };

            return View(model);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to load sample request {RequestId}.",
                id);

            TempData["ErrorMessage"] =
                "دریافت جزئیات درخواست با مشکل مواجه شد.";

            return RedirectToAction(nameof(Index));
        }
    }


    // =========================================================
    // Edit
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Edit(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (!await HasPermissionAsync(EditPermission))
            return Forbid();

        var request =
            await GetOwnedRequestAsync(id, cancellationToken);

        if (request is null)
            return NotFound();

        if (!IsStatus(request.Status, "Draft"))
            return RedirectToAction(nameof(Details), new { id });

        var model = new UpdateSampleRequestViewModel
        {
            Title = request.Title,
            Description = request.Description,
            SampleName = request.SampleName,
            SampleDescription = request.SampleDescription,
            RequestedSampleType = GetSampleTypeNumber(
                request.RequestedSampleType),
            SampleSource = request.SampleSource,
            Priority = GetPriorityNumber(request.Priority)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        Guid id,
        UpdateSampleRequestViewModel model,
        CancellationToken cancellationToken)
    {
        if (!await HasPermissionAsync(EditPermission))
            return Forbid();

        ValidateSampleType(
            model.RequestedSampleType,
            nameof(UpdateSampleRequestViewModel.RequestedSampleType));

        if (!ModelState.IsValid)
            return View(model);

        var request =
            await GetOwnedRequestAsync(id, cancellationToken);

        if (request is null)
            return NotFound();

        if (!IsStatus(request.Status, "Draft"))
            return RedirectToAction(nameof(Details), new { id });

        try
        {
            NormalizeUpdateModel(model);

            await _limsApiClient.UpdateSampleRequestAsync(
                id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] =
                "اطلاعات درخواست با موفقیت به‌روزرسانی شد.";

            return RedirectToAction(nameof(Details), new { id });
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to update sample request {RequestId}.",
                id);

            TempData["ErrorMessage"] =
                "به‌روزرسانی درخواست با مشکل مواجه شد.";

            return View(model);
        }
    }

    // =========================================================
    // Submit
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Submit(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteOwnerActionAsync(
            id,
            SubmitPermission,
            "Draft",
            "درخواست برای بررسی ارسال شد.",
            (requestId, token) =>
                _limsApiClient.SubmitSampleRequestAsync(
                    requestId,
                    token),
            cancellationToken);
    }

    // =========================================================
    // Start Review
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> StartReview(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteReviewActionAsync(
            id,
            ReviewPermission,
            "Submitted",
            "بررسی درخواست آغاز شد.",
            (requestId, token) =>
                _limsApiClient.StartSampleRequestReviewAsync(
                    requestId,
                    token),
            cancellationToken);
    }

    // =========================================================
    // Approve
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(
        Guid id,
        ApproveSampleRequestViewModel model,
        CancellationToken cancellationToken)
    {
        if (!await HasPermissionAsync(ApprovePermission))
            return Forbid();

        if (model.LaboratoryId == Guid.Empty)
        {
            ModelState.AddModelError(
                nameof(model.LaboratoryId),
                "انتخاب آزمایشگاه الزامی است.");
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] =
                "لطفاً آزمایشگاه موردنظر را انتخاب کنید.";

            return RedirectToAction(nameof(Details), new { id });
        }

        return await ExecuteReviewActionAsync(
            id,
            ApprovePermission,
            "UnderReview",
            "درخواست با موفقیت تأیید شد.",
            (requestId, token) =>
                _limsApiClient.ApproveSampleRequestAsync(
                    requestId,
                    model,
                    token),
            cancellationToken);
    }

    // =========================================================
    // Reject
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(
        Guid id,
        RejectSampleRequestViewModel model,
        CancellationToken cancellationToken)
    {
        if (!await HasPermissionAsync(RejectPermission))
            return Forbid();

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] =
                "وارد کردن دلیل رد درخواست الزامی است.";

            return RedirectToAction(nameof(Details), new { id });
        }

        return await ExecuteReviewActionAsync(
            id,
            RejectPermission,
            "UnderReview",
            "درخواست رد شد.",
            (requestId, token) =>
                _limsApiClient.RejectSampleRequestAsync(
                    requestId,
                    model,
                    token),
            cancellationToken);
    }

    // =========================================================
    // Cancel
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(
        Guid id,
        CancelSampleRequestViewModel model,
        CancellationToken cancellationToken)
    {
        if (!await HasPermissionAsync(CancelPermission))
            return Forbid();

        model.Reason = Normalize(model.Reason);

        return await ExecuteOwnerActionAsync(
            id,
            CancelPermission,
            ["Draft", "Submitted", "UnderReview"],
            "درخواست لغو شد.",
            (requestId, token) =>
                _limsApiClient.CancelSampleRequestAsync(
                    requestId,
                    model,
                    token),
            cancellationToken);
    }

    // =========================================================
    // Fulfill
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Fulfill(
        Guid id,
        Guid sampleId,
        CancellationToken cancellationToken)
    {
        if (sampleId == Guid.Empty)
        {
            TempData["ErrorMessage"] =
                "انتخاب نمونه برای تکمیل درخواست الزامی است.";

            return RedirectToAction(nameof(Details), new { id });
        }

        return await ExecuteReviewActionAsync(
            id,
            FulfillPermission,
            "Approved",
            "درخواست با نمونه انتخاب‌شده تکمیل شد.",
            (requestId, token) =>
                _limsApiClient.FulfillSampleRequestAsync(
                    requestId,
                    sampleId,
                    token),
            cancellationToken);
    }

    // =========================================================
    // Owner Action Execution
    // =========================================================

    private async Task<IActionResult> ExecuteOwnerActionAsync(
        Guid id,
        string permission,
        string expectedStatus,
        string successMessage,
        Func<Guid, CancellationToken, Task> operation,
        CancellationToken cancellationToken)
    {
        return await ExecuteOwnerActionAsync(
            id,
            permission,
            [expectedStatus],
            successMessage,
            operation,
            cancellationToken);
    }

    private async Task<IActionResult> ExecuteOwnerActionAsync(
        Guid id,
        string permission,
        string[] expectedStatuses,
        string successMessage,
        Func<Guid, CancellationToken, Task> operation,
        CancellationToken cancellationToken)
    {
        if (!await HasPermissionAsync(permission))
            return Forbid();

        var request =
            await GetOwnedRequestAsync(id, cancellationToken);

        if (request is null)
            return NotFound();

        if (!expectedStatuses.Any(
            status => IsStatus(request.Status, status)))
        {
            TempData["ErrorMessage"] =
                "این عملیات با وضعیت فعلی درخواست امکان‌پذیر نیست.";

            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            await operation(id, cancellationToken);

            TempData["SuccessMessage"] = successMessage;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Sample request operation failed. RequestId: {RequestId}, Permission: {Permission}",
                id,
                permission);

            TempData["ErrorMessage"] =
                "اجرای عملیات با مشکل مواجه شد. لطفاً دوباره تلاش کنید.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    // =========================================================
    // Review Action Execution
    // =========================================================

    private async Task<IActionResult> ExecuteReviewActionAsync(
        Guid id,
        string permission,
        string expectedStatus,
        string successMessage,
        Func<Guid, CancellationToken, Task> operation,
        CancellationToken cancellationToken)
    {
        if (!await HasPermissionAsync(permission))
            return Forbid();

        var request =
            await _limsApiClient.GetSampleRequestDetailsAsync(
                id,
                cancellationToken);

        if (request is null)
            return NotFound();

        if (!IsStatus(request.Status, expectedStatus))
        {
            TempData["ErrorMessage"] =
                "این عملیات با وضعیت فعلی درخواست امکان‌پذیر نیست.";

            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            await operation(id, cancellationToken);

            TempData["SuccessMessage"] = successMessage;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Sample request review operation failed. RequestId: {RequestId}, Permission: {Permission}",
                id,
                permission);

            TempData["ErrorMessage"] =
                "اجرای عملیات با مشکل مواجه شد. لطفاً دوباره تلاش کنید.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    // =========================================================
    // Access Control
    // =========================================================

    private async Task<bool> HasPermissionAsync(string permission)
    {
        var result = await _authorizationService.AuthorizeAsync(
            User,
            $"{PermissionPrefix}{permission}");

        return result.Succeeded;
    }

    private static bool IsOwner(
        SampleRequestViewModel request,
        string userId)
    {
        return string.Equals(
            request.RequestedByUserId,
            userId,
            StringComparison.Ordinal);
    }

    private async Task<bool> CanAccessRequestAsync(
        SampleRequestViewModel request)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user is null)
            return false;

        if (IsOwner(request, user.Id))
            return true;

        return await HasPermissionAsync(ReviewPermission);
    }

    private async Task<SampleRequestViewModel?> GetOwnedRequestAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return null;

        var request =
            await _limsApiClient.GetSampleRequestDetailsAsync(
                id,
                cancellationToken);

        if (request is null)
            return null;

        var user = await _userManager.GetUserAsync(User);

        if (user is null || !IsOwner(request, user.Id))
            return null;

        return request;
    }

    // =========================================================
    // Validation and Mapping
    // =========================================================

    private void ValidateSampleType(
        int sampleType,
        string propertyName)
    {
        int[] validTypes = [1, 2, 3, 4, 5, 6, 99];

        if (!validTypes.Contains(sampleType))
        {
            ModelState.AddModelError(
                propertyName,
                "نوع نمونه انتخاب‌شده معتبر نیست.");
        }
    }

    private static void NormalizeCreateModel(
        CreateSampleRequestViewModel model)
    {
        model.RequestCode = model.RequestCode.Trim();
        model.Title = model.Title.Trim();
        model.SampleName = model.SampleName.Trim();

        model.Description = Normalize(model.Description);
        model.SampleDescription = Normalize(model.SampleDescription);
        model.SampleSource = Normalize(model.SampleSource);
    }

    private static void NormalizeUpdateModel(
        UpdateSampleRequestViewModel model)
    {
        model.Title = model.Title.Trim();
        model.SampleName = model.SampleName.Trim();

        model.Description = Normalize(model.Description);
        model.SampleDescription = Normalize(model.SampleDescription);
        model.SampleSource = Normalize(model.SampleSource);
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static bool IsStatus(
        string? actual,
        string expected)
    {
        var normalized = actual?
            .Replace("_", "")
            .Replace(" ", "")
            .Replace("-", "");

        return string.Equals(
            normalized,
            expected,
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsOneOf(
        string? actual,
        params string[] expected)
    {
        return expected.Any(
            status => IsStatus(actual, status));
    }

    private static int GetSampleTypeNumber(string? value)
    {
        return value?.ToLowerInvariant() switch
        {
            "solid" => 1,
            "liquid" => 2,
            "gas" => 3,
            "powder" => 4,
            "biological" => 5,
            "environmental" => 6,
            "other" => 99,
            _ => 1
        };
    }

    private static int GetPriorityNumber(string? value)
    {
        return value?.ToLowerInvariant() switch
        {
            "low" => 1,
            "normal" => 2,
            "high" => 3,
            "urgent" => 4,
            _ => 2
        };
    }
}
