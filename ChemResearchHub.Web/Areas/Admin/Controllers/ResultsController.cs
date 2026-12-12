
using ChemResearchHub.Infrastructure.Identity;
using ChemResearchHub.Web.Authorization.Services;
using ChemResearchHub.Web.Models.Lims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ChemResearchHub.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class ResultsController : Controller
{
    private readonly ILimsApiClient _limsApiClient;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<ResultsController> _logger;

    public ResultsController(
        ILimsApiClient limsApiClient,
        UserManager<ApplicationUser> userManager,
        ILogger<ResultsController> logger)
    {
        _limsApiClient = limsApiClient;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(Guid? laboratoryId)
    {
        try
        {
            var laboratories = await _limsApiClient.GetLaboratoriesAsync();

            var model = new ResultsIndexViewModel
            {
                SelectedLaboratoryId = laboratoryId,
                Laboratories = laboratories,
                Results = laboratoryId.HasValue
                    ? await _limsApiClient.GetResultsByLaboratoryAsync(laboratoryId.Value)
                    : []
            };

            return View(model);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load analysis results.");

            TempData["ErrorMessage"] = "خطا در دریافت نتایج آزمایش‌ها از سرویس LIMS.";

            return View(new ResultsIndexViewModel());
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create(Guid? laboratoryId)
    {
        try
        {
            var model = new CreateResultPageViewModel();

            if (laboratoryId.HasValue)
                model.Result.LaboratoryId = laboratoryId.Value;

            await PopulateCreatePageAsync(model);

            return View(model);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load result creation page.");

            TempData["ErrorMessage"] = "خطا در دریافت اطلاعات مورد نیاز.";

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateResultPageViewModel page)
    {
        var model = page.Result;

        try
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser is null)
                return Challenge();

            if (model.LaboratoryId == Guid.Empty)
                ModelState.AddModelError(
                    "Result.LaboratoryId",
                    "انتخاب آزمایشگاه الزامی است.");

            if (model.ExperimentId == Guid.Empty)
                ModelState.AddModelError(
                    "Result.ExperimentId",
                    "انتخاب آزمایش الزامی است.");

            if (model.SampleId == Guid.Empty)
                ModelState.AddModelError(
                    "Result.SampleId",
                    "انتخاب نمونه الزامی است.");

            if (ModelState.IsValid)
            {
                var experiments = await _limsApiClient
                    .GetExperimentsByLaboratoryAsync(model.LaboratoryId);

                var samples = await _limsApiClient
                    .GetSamplesByLaboratoryAsync(model.LaboratoryId);

                var selectedExperiment = experiments.FirstOrDefault(
                    x => x.Id == model.ExperimentId);

                if (selectedExperiment is null)
                {
                    ModelState.AddModelError(
                        "Result.ExperimentId",
                        "آزمایش انتخاب‌شده متعلق به این آزمایشگاه نیست.");
                }
                else if (selectedExperiment.SampleId != model.SampleId)
                {
                    ModelState.AddModelError(
                        "Result.SampleId",
                        "نمونه انتخاب‌شده با آزمایش انتخاب‌شده مطابقت ندارد.");
                }

                if (!samples.Any(x => x.Id == model.SampleId))
                {
                    ModelState.AddModelError(
                        "Result.SampleId",
                        "نمونه انتخاب‌شده متعلق به این آزمایشگاه نیست.");
                }

                if (model.InstrumentId.HasValue)
                {
                    var instruments = await _limsApiClient
                        .GetInstrumentsByLaboratoryAsync(model.LaboratoryId);

                    var instrument = instruments.FirstOrDefault(
                        x => x.Id == model.InstrumentId.Value);

                    if (instrument is null || !instrument.CanBeSelected)
                    {
                        ModelState.AddModelError(
                            "Result.InstrumentId",
                            "دستگاه انتخاب‌شده معتبر یا قابل استفاده نیست.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateCreatePageAsync(page);
                return View(page);
            }

            await _limsApiClient.CreateResultAsync(model);

            TempData["SuccessMessage"] = "نتیجه آزمایش با موفقیت ایجاد شد.";

            return RedirectToAction(nameof(Index), new
            {
                laboratoryId = model.LaboratoryId
            });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to create analysis result.");

            ModelState.AddModelError(
                string.Empty,
                "ایجاد نتیجه آزمایش انجام نشد. لطفاً اطلاعات را بررسی کنید.");

            try
            {
                await PopulateCreatePageAsync(page);
                return View(page);
            }
            catch (Exception reloadException)
                when (IsIntegrationException(reloadException))
            {
                _logger.LogError(
                    reloadException,
                    "Failed to reload result creation data.");

                TempData["ErrorMessage"] =
                    "خطا در دریافت اطلاعات مورد نیاز.";

                return RedirectToAction(nameof(Index));
            }
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        try
        {
            var details = await _limsApiClient.GetResultDetailsAsync(id);

            if (details is null)
                return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser is null)
                return Challenge();

            var result = details.Result;
            var isCreator = result.CreatedByUserId == currentUser.Id;
            var isAssignedReviewer =
                result.ReviewedByUserId == currentUser.Id;

            details.CanStartReview =
                string.Equals(result.Status, "Submitted", StringComparison.OrdinalIgnoreCase) && !isCreator;

            details.CanApprove =
                string.Equals(result.Status, "UnderReview", StringComparison.OrdinalIgnoreCase) && isAssignedReviewer;

            details.CanReject =
                string.Equals(result.Status, "UnderReview", StringComparison.OrdinalIgnoreCase) && isAssignedReviewer;

            details.CanReturnToDraft =
                string.Equals(result.Status, "Rejected", StringComparison.OrdinalIgnoreCase) && isCreator;

            return View(details);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load result details: {ResultId}", id);

            TempData["ErrorMessage"] =
                "خطا در دریافت جزئیات نتیجه آزمایش.";

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var details = await _limsApiClient.GetResultDetailsAsync(id);

            if (details is null)
                return NotFound();

            if (!details.Result.CanEdit)
            {
                TempData["ErrorMessage"] =
                    "فقط نتایج در وضعیت پیش‌نویس قابل ویرایش هستند.";

                return RedirectToAction(nameof(Details), new { id });
            }

            var instruments = await _limsApiClient
                .GetInstrumentsByLaboratoryAsync(details.Result.LaboratoryId);

            var model = new EditResultPageViewModel
            {
                ResultId = id,
                Result = new UpdateResultViewModel
                {
                    Title = details.Result.Title,
                    Description = details.Result.Description,
                    InstrumentId = details.Result.InstrumentId
                },
                Instruments = instruments
                    .Where(x => x.CanBeSelected)
                    .ToList()
            };

            return View(model);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load result edit page: {ResultId}", id);

            TempData["ErrorMessage"] = "خطا در دریافت اطلاعات نتیجه.";

            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [FromRoute(Name = "id")] Guid resultId,
        EditResultPageViewModel page)
    {
        try
        {
            var details = await _limsApiClient.GetResultDetailsAsync(resultId);

            if (details is null)
                return NotFound();

            if (!details.Result.CanEdit)
            {
                TempData["ErrorMessage"] =
                    "این نتیجه در وضعیت فعلی قابل ویرایش نیست.";

                return RedirectToAction(nameof(Details), new { id = resultId });
            }

            if (page.Result.InstrumentId.HasValue)
            {
                var instruments = await _limsApiClient
                    .GetInstrumentsByLaboratoryAsync(details.Result.LaboratoryId);

                var instrument = instruments.FirstOrDefault(
                    x => x.Id == page.Result.InstrumentId.Value);

                if (instrument is null || !instrument.CanBeSelected)
                {
                    ModelState.AddModelError(
                        "Result.InstrumentId",
                        "دستگاه انتخاب‌شده معتبر یا قابل استفاده نیست.");
                }
            }

            if (!ModelState.IsValid)
            {
                page.ResultId = resultId;

                var instruments = await _limsApiClient
                    .GetInstrumentsByLaboratoryAsync(details.Result.LaboratoryId);

                page.Instruments = instruments
                    .Where(x => x.CanBeSelected)
                    .ToList();

                return View(page);
            }

            await _limsApiClient.UpdateResultAsync(
                resultId,
                page.Result);

            TempData["SuccessMessage"] = "اطلاعات نتیجه با موفقیت ویرایش شد.";

            return RedirectToAction(nameof(Details), new { id = resultId });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to update result: {ResultId}", resultId);

            ModelState.AddModelError(
                string.Empty,
                "ویرایش نتیجه انجام نشد.");

            try
            {
                var details = await _limsApiClient.GetResultDetailsAsync(resultId);

                if (details is null)
                    return NotFound();

                page.ResultId = resultId;

                var instruments = await _limsApiClient
                    .GetInstrumentsByLaboratoryAsync(details.Result.LaboratoryId);

                page.Instruments = instruments
                    .Where(x => x.CanBeSelected)
                    .ToList();

                return View(page);
            }
            catch (Exception reloadException)
                when (IsIntegrationException(reloadException))
            {
                _logger.LogError(
                    reloadException,
                    "Failed to reload result edit page.");

                return RedirectToAction(nameof(Details), new { id = resultId });
            }
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> AddEntry(
        [FromRoute(Name = "id")] Guid resultId,
        ResultEntryInputViewModel model)
    {
        return ExecuteResultOperationAsync(
            resultId,
            () => _limsApiClient.AddResultEntryAsync(resultId, model),
            "پارامتر نتیجه با موفقیت اضافه شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> UpdateEntry(
        [FromRoute(Name = "id")] Guid resultId,
        Guid entryId,
        ResultEntryInputViewModel model)
    {
        return ExecuteResultOperationAsync(
            resultId,
            () => _limsApiClient.UpdateResultEntryAsync(
                resultId,
                entryId,
                model),
            "پارامتر نتیجه با موفقیت ویرایش شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> RemoveEntry(
        [FromRoute(Name = "id")] Guid resultId,
        Guid entryId)
    {
        return ExecuteResultOperationAsync(
            resultId,
            () => _limsApiClient.RemoveResultEntryAsync(resultId, entryId),
            "پارامتر نتیجه با موفقیت حذف شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Submit(
        [FromRoute(Name = "id")] Guid resultId)
    {
        return ExecuteResultOperationAsync(
            resultId,
            () => _limsApiClient.SubmitResultAsync(resultId),
            "نتیجه برای بررسی ارسال شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> StartReview(
        [FromRoute(Name = "id")] Guid resultId)
    {
        return ExecuteResultOperationAsync(
            resultId,
            () => _limsApiClient.StartResultReviewAsync(resultId),
            "فرایند بررسی نتیجه آغاز شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Approve(
        [FromRoute(Name = "id")] Guid resultId,
        ApproveResultViewModel model)
    {
        return ExecuteResultOperationAsync(
            resultId,
            () => _limsApiClient.ApproveResultAsync(resultId, model),
            "نتیجه با موفقیت تأیید شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reject(
        [FromRoute(Name = "id")] Guid resultId,
        RejectResultViewModel model)
    {
        return ExecuteResultOperationAsync(
            resultId,
            () => _limsApiClient.RejectResultAsync(resultId, model),
            "نتیجه رد شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> ReturnToDraft(
        [FromRoute(Name = "id")] Guid resultId)
    {
        return ExecuteResultOperationAsync(
            resultId,
            () => _limsApiClient.ReturnResultToDraftAsync(resultId),
            "نتیجه به وضعیت پیش‌نویس بازگردانده شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Archive(
        [FromRoute(Name = "id")] Guid resultId)
    {
        return ExecuteResultOperationAsync(
            resultId,
            () => _limsApiClient.ArchiveResultAsync(resultId),
            "نتیجه بایگانی شد.");
    }

    private async Task<IActionResult> ExecuteResultOperationAsync(
        Guid resultId,
        Func<Task> operation,
        string successMessage)
    {
        try
        {
            await operation();

            TempData["SuccessMessage"] = successMessage;
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Result operation failed. ResultId: {ResultId}",
                resultId);

            TempData["ErrorMessage"] =
                "انجام عملیات روی نتیجه با خطا مواجه شد. وضعیت و دسترسی خود را بررسی کنید.";
        }

        return RedirectToAction(nameof(Details), new { id = resultId });
    }

    [HttpGet]
    public async Task<IActionResult> GetLaboratoryData(
    Guid laboratoryId,
    CancellationToken cancellationToken)
    {
        if (laboratoryId == Guid.Empty)
            return BadRequest();

        try
        {
            var experiments = await _limsApiClient
                .GetExperimentsByLaboratoryAsync(
                    laboratoryId,
                    cancellationToken);

            var samples = await _limsApiClient
                .GetSamplesByLaboratoryAsync(
                    laboratoryId,
                    cancellationToken);

            var instruments = await _limsApiClient
                .GetInstrumentsByLaboratoryAsync(
                    laboratoryId,
                    cancellationToken);

            return Json(new
            {
                experiments = experiments.Select(x => new
                {
                    id = x.Id,
                    title = x.Title,
                    sampleId = x.SampleId
                }),

                samples = samples.Select(x => new
                {
                    id = x.Id,
                    sampleCode = x.SampleCode
                }),

                instruments = instruments
                    .Where(x => x.CanBeSelected)
                    .Select(x => new
                    {
                        id = x.Id,
                        instrumentCode = x.InstrumentCode,
                        name = x.Name
                    })
            });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to load laboratory data: {LaboratoryId}",
                laboratoryId);

            return StatusCode(
                StatusCodes.Status502BadGateway,
                new { message = "دریافت اطلاعات آزمایشگاه از LIMS ناموفق بود." });
        }
    }

    private async Task PopulateCreatePageAsync(
        CreateResultPageViewModel page)
    {
        page.Laboratories = await _limsApiClient.GetLaboratoriesAsync();

        if (page.Result.LaboratoryId == Guid.Empty)
        {
            page.Experiments = [];
            page.Samples = [];
            page.Instruments = [];
            return;
        }

        page.Experiments = await _limsApiClient
            .GetExperimentsByLaboratoryAsync(page.Result.LaboratoryId);

        page.Samples = await _limsApiClient
            .GetSamplesByLaboratoryAsync(page.Result.LaboratoryId);

        var instruments = await _limsApiClient
            .GetInstrumentsByLaboratoryAsync(page.Result.LaboratoryId);

        page.Instruments = instruments
            .Where(x => x.CanBeSelected)
            .ToList();
    }

    private static bool IsIntegrationException(Exception ex)
    {
        return ex is LimsApiException
            or HttpRequestException
            or TaskCanceledException
            or UnauthorizedAccessException
            or InvalidOperationException;
    }
}

