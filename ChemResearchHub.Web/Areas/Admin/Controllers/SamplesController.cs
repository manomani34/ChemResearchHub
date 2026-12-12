
using ChemResearchHub.Web.Authorization.Services;
using ChemResearchHub.Web.Models.Lims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ChemResearchHub.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class SamplesController : Controller
{
    private readonly ILimsApiClient _limsApiClient;
    private readonly ILogger<SamplesController> _logger;

    public SamplesController(
        ILimsApiClient limsApiClient,
        ILogger<SamplesController> logger)
    {
        _limsApiClient = limsApiClient;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(Guid? laboratoryId,
                                           CancellationToken cancellationToken)
    {
        try
        {
            var laboratories =
                await _limsApiClient.GetLaboratoriesAsync(cancellationToken);

            IReadOnlyCollection<SampleViewModel> samples = [];

            if (laboratoryId.HasValue)
            {
                if (laboratoryId.Value == Guid.Empty ||
                    !laboratories.Any(x => x.Id == laboratoryId.Value))
                {
                    return NotFound();
                }

                samples = await _limsApiClient.GetSamplesByLaboratoryAsync(
                    laboratoryId.Value,
                    cancellationToken);
            }

            return View(new SamplesIndexViewModel(
                laboratories,
                samples,
                laboratoryId));
        }
        catch (Exception exception) when (IsLimsConnectionException(exception))
        {
            LogLimsException(exception, "loading samples");

            return View(new SamplesIndexViewModel(
                [],
                errorMessage: GetErrorMessage(exception)));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create(Guid? laboratoryId,
                                            CancellationToken cancellationToken)
    {
        var model = new RegisterSampleViewModel
        {
            LaboratoryId = laboratoryId ?? Guid.Empty
        };

        await PopulateLaboratoriesAsync(cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        RegisterSampleViewModel model,
        CancellationToken cancellationToken)
    {
        model.SampleCode = model.SampleCode.Trim();
        model.Name = model.Name.Trim();
        model.Description = Normalize(model.Description);
        model.Source = Normalize(model.Source);

        if (!IsValidSampleType(model.Type))
        {
            ModelState.AddModelError(nameof(model.Type), "نوع نمونه معتبر نیست.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateLaboratoriesAsync(cancellationToken);
            return View(model);
        }

        try
        {
            await _limsApiClient.RegisterSampleAsync(model, cancellationToken);

            TempData["SuccessMessage"] = "نمونه با موفقیت ثبت شد.";

            return RedirectToAction(
                nameof(Index),
                new { laboratoryId = model.LaboratoryId });
        }
        catch (Exception exception) when (IsLimsConnectionException(exception))
        {
            LogLimsException(exception, "registering sample");

            ModelState.AddModelError(
                string.Empty,
                GetErrorMessage(exception));

            await PopulateLaboratoriesAsync(cancellationToken);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id,
                                             CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return BadRequest();

        try
        {
            var sample = await _limsApiClient.GetSampleDetailsAsync(
                id,
                cancellationToken);

            if (sample is null)
                return NotFound();

            return View(sample);
        }
        catch (Exception exception) when (IsLimsConnectionException(exception))
        {
            LogLimsException(exception, "loading sample details");

            TempData["ErrorMessage"] = GetErrorMessage(exception);
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id,
                                          CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return BadRequest();

        try
        {
            var sample = await _limsApiClient.GetSampleDetailsAsync(
                id,
                cancellationToken);

            if (sample is null)
                return NotFound();

            if (!CanEdit(sample.Status))
            {
                TempData["ErrorMessage"] =
                    "ویرایش این نمونه با وضعیت فعلی آن امکان‌پذیر نیست.";

                return RedirectToAction(nameof(Details), new { id });
            }

            return View(new UpdateSampleViewModel
            {
                Id = sample.Id,
                LaboratoryId = sample.LaboratoryId,
                SampleCode = sample.SampleCode,
                Name = sample.Name,
                Description = sample.Description,
                Source = sample.Source
            });
        }
        catch (Exception exception) when (IsLimsConnectionException(exception))
        {
            LogLimsException(exception, "loading sample for editing");

            TempData["ErrorMessage"] = GetErrorMessage(exception);
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        UpdateSampleViewModel model,
        CancellationToken cancellationToken)
    {
        if (model.Id == Guid.Empty)
            return BadRequest();

        model.Name = model.Name.Trim();
        model.Description = Normalize(model.Description);
        model.Source = Normalize(model.Source);

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var sample = await _limsApiClient.GetSampleDetailsAsync(
                model.Id,
                cancellationToken);

            if (sample is null)
                return NotFound();

            if (!CanEdit(sample.Status))
            {
                TempData["ErrorMessage"] =
                    "ویرایش این نمونه با وضعیت فعلی آن امکان‌پذیر نیست.";

                return RedirectToAction(nameof(Details), new { id = model.Id });
            }

            await _limsApiClient.UpdateSampleAsync(
                model.Id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] = "اطلاعات نمونه با موفقیت ویرایش شد.";

            return RedirectToAction(nameof(Details), new { id = model.Id });
        }
        catch (Exception exception) when (IsLimsConnectionException(exception))
        {
            LogLimsException(exception, "updating sample");

            ModelState.AddModelError(
                string.Empty,
                GetErrorMessage(exception));

            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Receive(Guid id, CancellationToken cancellationToken) =>
        ExecuteActionAsync(id, "دریافت نمونه",
            () => _limsApiClient.ReceiveSampleAsync(id, cancellationToken),
            cancellationToken);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> StartPreparation(Guid id, CancellationToken cancellationToken) =>
        ExecuteActionAsync(id, "شروع آماده‌سازی نمونه",
            () => _limsApiClient.StartSamplePreparationAsync(id, cancellationToken),
            cancellationToken);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> MarkReadyForAnalysis(Guid id, CancellationToken cancellationToken) =>
        ExecuteActionAsync(id, "آماده‌سازی نمونه برای آنالیز",
            () => _limsApiClient.MarkSampleReadyForAnalysisAsync(id, cancellationToken),
            cancellationToken);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> StartAnalysis(Guid id, CancellationToken cancellationToken) =>
        ExecuteActionAsync(id, "شروع آنالیز نمونه",
            () => _limsApiClient.StartSampleAnalysisAsync(id, cancellationToken),
            cancellationToken);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CompleteAnalysis(Guid id, CancellationToken cancellationToken) =>
        ExecuteActionAsync(id, "تکمیل آنالیز نمونه",
            () => _limsApiClient.CompleteSampleAnalysisAsync(id, cancellationToken),
            cancellationToken);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reject(
        Guid id,
        RejectSampleViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "دلیل رد نمونه معتبر نیست.";
            return Task.FromResult<IActionResult>(
                RedirectToAction(nameof(Details), new { id }));
        }

        model.Reason = model.Reason.Trim();

        return ExecuteActionAsync(id, "رد نمونه",
            () => _limsApiClient.RejectSampleAsync(id, model, cancellationToken),
            cancellationToken);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Assign(
        Guid id,
        AssignSampleViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "شناسه کاربر معتبر نیست.";
            return Task.FromResult<IActionResult>(
                RedirectToAction(nameof(Details), new { id }));
        }

        model.UserId = model.UserId.Trim();

        return ExecuteActionAsync(id, "تخصیص نمونه",
            () => _limsApiClient.AssignSampleAsync(id, model, cancellationToken),
            cancellationToken);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Unassign(Guid id, CancellationToken cancellationToken) =>
        ExecuteActionAsync(id, "لغو تخصیص نمونه",
            () => _limsApiClient.UnassignSampleAsync(id, cancellationToken),
            cancellationToken);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken) =>
        ExecuteActionAsync(id, "بایگانی نمونه",
            () => _limsApiClient.ArchiveSampleAsync(id, cancellationToken),
            cancellationToken);

    private async Task<IActionResult> ExecuteActionAsync(
        Guid id,
        string operation,
        Func<Task> action,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return BadRequest();

        try
        {
            await action();

            TempData["SuccessMessage"] =
                $"{operation} با موفقیت انجام شد.";
        }
        catch (Exception exception) when (IsLimsConnectionException(exception))
        {
            LogLimsException(exception, operation);

            TempData["ErrorMessage"] = GetErrorMessage(exception);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateLaboratoriesAsync(
        CancellationToken cancellationToken)
    {
        var laboratories =
            await _limsApiClient.GetLaboratoriesAsync(cancellationToken);

        ViewBag.Laboratories = laboratories
            .Select(x => new SelectListItem(
                $"{x.Name} ({x.Code})",
                x.Id.ToString()))
            .ToList();
    }

    private static bool CanEdit(string status) =>
        status is "Registered" or "Received" or "InPreparation" or "ReadyForAnalysis";

    private static bool IsValidSampleType(int type) =>
        type is 1 or 2 or 3 or 4 or 5 or 6 or 99;

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool IsLimsConnectionException(Exception exception) =>
        exception is LimsApiException
            or HttpRequestException
            or TaskCanceledException
            or UnauthorizedAccessException
            or InvalidOperationException;

    private void LogLimsException(Exception exception, string operation)
    {
        if (exception is LimsApiException apiException)
        {
            _logger.LogWarning(
                "LIMS API returned status code {StatusCode} while {Operation}.",
                apiException.StatusCode,
                operation);
        }
        else
        {
            _logger.LogError(
                exception,
                "An error occurred while {Operation}.",
                operation);
        }
    }

    private static string GetErrorMessage(Exception exception)
    {
        if (exception is LimsApiException apiException)
        {
            return apiException.StatusCode switch
            {
                StatusCodes.Status400BadRequest =>
                    "اطلاعات یا عملیات درخواستی توسط سامانه LIMS پذیرفته نشد.",

                StatusCodes.Status401Unauthorized =>
                    "احراز هویت ارتباط با سامانه LIMS ناموفق بود.",

                StatusCodes.Status403Forbidden =>
                    "دسترسی لازم برای انجام این عملیات وجود ندارد.",

                StatusCodes.Status404NotFound =>
                    "نمونه یا آزمایشگاه موردنظر پیدا نشد.",

                StatusCodes.Status409Conflict =>
                    "این عملیات با وضعیت فعلی نمونه امکان‌پذیر نیست.",

                _ =>
                    "درخواست به سامانه LIMS با خطا مواجه شد."
            };
        }

        return exception switch
        {
            HttpRequestException =>
                "ارتباط با سامانه LIMS برقرار نشد.",

            TaskCanceledException =>
                "زمان انتظار برای ارتباط با سامانه LIMS به پایان رسید.",

            UnauthorizedAccessException =>
                "ایجاد مجوز دسترسی به سامانه LIMS امکان‌پذیر نیست.",

            InvalidOperationException =>
                "تنظیمات ارتباط با سامانه LIMS صحیح نیست یا پاسخ دریافتی معتبر نیست.",

            _ =>
                "عملیات با خطا مواجه شد."
        };
    }
}
