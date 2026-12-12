
using ChemResearchHub.Infrastructure.Identity;
using ChemResearchHub.Web.Authorization.Services;
using ChemResearchHub.Web.Models.Lims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ChemResearchHub.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class ExperimentsController : Controller
{
    private readonly ILimsApiClient _limsApiClient;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<ExperimentsController> _logger;

    public ExperimentsController(
        ILimsApiClient limsApiClient,
        UserManager<ApplicationUser> userManager,
        ILogger<ExperimentsController> logger)
    {
        _limsApiClient = limsApiClient;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(Guid? laboratoryId,
                                           CancellationToken cancellationToken)
    {
        try
        {
            var laboratories = await _limsApiClient.GetLaboratoriesAsync(
                cancellationToken);

            IReadOnlyCollection<ExperimentViewModel> experiments = [];

            if (laboratoryId.HasValue)
            {
                var laboratoryExists = laboratories.Any(
                    x => x.Id == laboratoryId.Value);

                if (!laboratoryExists)
                {
                    return NotFound();
                }

                experiments = await _limsApiClient.GetExperimentsByLaboratoryAsync(
                    laboratoryId.Value,
                    cancellationToken);
            }

            return View(new ExperimentsIndexViewModel(
                laboratories,
                experiments,
                laboratoryId));
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load experiments.");

            return View(new ExperimentsIndexViewModel(
                [],
                errorMessage: "دریافت اطلاعات آزمایش‌ها با خطا مواجه شد."));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create(Guid? laboratoryId,
                                            CancellationToken cancellationToken)
    {
        if (!laboratoryId.HasValue || laboratoryId.Value == Guid.Empty)
        {
            TempData["ErrorMessage"] = "ابتدا یک آزمایشگاه انتخاب کنید.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var laboratories = await _limsApiClient.GetLaboratoriesAsync(
                cancellationToken);

            var laboratory = laboratories.FirstOrDefault(
                x => x.Id == laboratoryId.Value);

            if (laboratory is null)
            {
                return NotFound();
            }

            var model = new CreateExperimentViewModel
            {
                LaboratoryId = laboratoryId.Value
            };

            PopulateLaboratories(laboratories, model.LaboratoryId);

            await PopulateSamplesAsync(model, cancellationToken);

            return View(model);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to prepare experiment creation.");

            TempData["ErrorMessage"] = "دریافت اطلاعات مورد نیاز با خطا مواجه شد.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateExperimentViewModel model,
        CancellationToken cancellationToken)
    {
        model.ExperimentCode = model.ExperimentCode?.Trim() ?? string.Empty;
        model.Title = model.Title?.Trim() ?? string.Empty;
        model.Description = NormalizeOptionalText(model.Description);

        if (model.LaboratoryId == Guid.Empty)
        {
            ModelState.AddModelError(
                nameof(model.LaboratoryId),
                "انتخاب آزمایشگاه الزامی است.");
        }

        if (model.SampleId == Guid.Empty)
        {
            ModelState.AddModelError(
                nameof(model.SampleId),
                "انتخاب نمونه الزامی است.");
        }

        try
        {
            var laboratories = await _limsApiClient.GetLaboratoriesAsync(
                cancellationToken);

            PopulateLaboratories(laboratories, model.LaboratoryId);

            var laboratoryExists = laboratories.Any(
                x => x.Id == model.LaboratoryId);

            if (!laboratoryExists)
            {
                ModelState.AddModelError(
                    nameof(model.LaboratoryId),
                    "آزمایشگاه انتخاب‌شده معتبر نیست.");
            }

            var samples = laboratoryExists
                ? await _limsApiClient.GetSamplesByLaboratoryAsync(
                    model.LaboratoryId,
                    cancellationToken)
                : [];

            if (model.SampleId != Guid.Empty &&
                !samples.Any(x => x.Id == model.SampleId))
            {
                ModelState.AddModelError(
                    nameof(model.SampleId),
                    "نمونه انتخاب‌شده متعلق به آزمایشگاه انتخاب‌شده نیست.");
            }

            if (!ModelState.IsValid)
            {
                model.AvailableSamples = samples;
                return View(model);
            }

            await _limsApiClient.CreateExperimentAsync(
    model,
    cancellationToken);

            TempData["SuccessMessage"] = "آزمایش با موفقیت ایجاد شد.";

            return RedirectToAction(
                nameof(Index),
                new { laboratoryId = model.LaboratoryId });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to create experiment.");

            ModelState.AddModelError(
                string.Empty,
                "ایجاد آزمایش با خطا مواجه شد. اطلاعات واردشده را بررسی کنید.");

            try
            {
                model.AvailableSamples =
                    await _limsApiClient.GetSamplesByLaboratoryAsync(
                        model.LaboratoryId,
                        cancellationToken);
            }
            catch (Exception reloadException) when (
                IsIntegrationException(reloadException))
            {
                _logger.LogError(
                    reloadException,
                    "Failed to reload samples after experiment creation error.");
            }

            try
            {
                var laboratories = await _limsApiClient.GetLaboratoriesAsync(
                    cancellationToken);

                PopulateLaboratories(laboratories, model.LaboratoryId);
            }
            catch (Exception reloadException) when (
                IsIntegrationException(reloadException))
            {
                _logger.LogError(
                    reloadException,
                    "Failed to reload laboratories after experiment creation error.");
            }

            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id,
                                             CancellationToken cancellationToken)
    {
        try
        {
            var experiment = await _limsApiClient.GetExperimentDetailsAsync(
                id,
                cancellationToken);

            if (experiment is null)
            {
                return NotFound();
            }

            return View(experiment);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load experiment {ExperimentId}.", id);

            TempData["ErrorMessage"] = "دریافت جزئیات آزمایش با خطا مواجه شد.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id,
                                          CancellationToken cancellationToken)
    {
        try
        {
            var experiment = await _limsApiClient.GetExperimentDetailsAsync(
                id,
                cancellationToken);

            if (experiment is null)
            {
                return NotFound();
            }

            if (!experiment.CanEdit)
            {
                TempData["ErrorMessage"] =
                    "فقط آزمایش‌های برنامه‌ریزی‌شده قابل ویرایش هستند.";

                return RedirectToAction(nameof(Details), new { id });
            }

            return View(new UpdateExperimentViewModel
            {
                Id = experiment.Id,
                Title = experiment.Title,
                Description = experiment.Description
            });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load experiment for editing.");

            TempData["ErrorMessage"] = "دریافت اطلاعات آزمایش با خطا مواجه شد.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        Guid id,
        UpdateExperimentViewModel model,
        CancellationToken cancellationToken)
    {
        model.Title = model.Title?.Trim() ?? string.Empty;
        model.Description = NormalizeOptionalText(model.Description);

        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var experiment = await _limsApiClient.GetExperimentDetailsAsync(
                id,
                cancellationToken);

            if (experiment is null)
            {
                return NotFound();
            }

            if (!experiment.CanEdit)
            {
                TempData["ErrorMessage"] =
                    "این آزمایش در وضعیت فعلی قابل ویرایش نیست.";

                return RedirectToAction(nameof(Details), new { id });
            }

            await _limsApiClient.UpdateExperimentAsync(
                id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] = "اطلاعات آزمایش به‌روزرسانی شد.";

            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to update experiment {ExperimentId}.", id);

            ModelState.AddModelError(
                string.Empty,
                "به‌روزرسانی آزمایش با خطا مواجه شد.");

            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Assign(
        Guid id,
        AssignExperimentViewModel model,
        CancellationToken cancellationToken)
    {
        return ExecuteActionAsync(
            id,
            "تخصیص آزمایش با موفقیت انجام شد.",
            () => _limsApiClient.AssignExperimentAsync(
                id, model, cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Unassign(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteActionAsync(
            id,
            "تخصیص آزمایش لغو شد.",
            () => _limsApiClient.UnassignExperimentAsync(
                id, cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Start(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteActionAsync(
            id,
            "آزمایش با موفقیت شروع شد.",
            () => _limsApiClient.StartExperimentAsync(
                id, cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Complete(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteActionAsync(
            id,
            "آزمایش با موفقیت تکمیل شد.",
            () => _limsApiClient.CompleteExperimentAsync(
                id, cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Cancel(
        Guid id,
        CancelExperimentViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "دلیل لغو آزمایش الزامی است.";
            return Task.FromResult<IActionResult>(
                RedirectToAction(nameof(Details), new { id }));
        }

        return ExecuteActionAsync(
            id,
            "آزمایش لغو شد.",
            () => _limsApiClient.CancelExperimentAsync(
                id, model, cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Archive(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteActionAsync(
            id,
            "آزمایش بایگانی شد.",
            () => _limsApiClient.ArchiveExperimentAsync(
                id, cancellationToken));
    }

    private async Task<IActionResult> ExecuteActionAsync(
        Guid id,
        string successMessage,
        Func<Task> operation)
    {
        try
        {
            var experiment = await _limsApiClient.GetExperimentDetailsAsync(id);

            if (experiment is null)
            {
                return NotFound();
            }

            await operation();

            TempData["SuccessMessage"] = successMessage;
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Experiment operation failed for {ExperimentId}.",
                id);

            TempData["ErrorMessage"] =
                "انجام عملیات با خطا مواجه شد. وضعیت آزمایش را بررسی کنید.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }
    private void PopulateLaboratories(
    IEnumerable<LaboratoryListItemViewModel> laboratories,
    Guid selectedLaboratoryId)
    {
        ViewBag.Laboratories = laboratories
            .Select(x => new SelectListItem(
                $"{x.Name} ({x.Code})",
                x.Id.ToString(),
                x.Id == selectedLaboratoryId))
            .ToList();
    }


    private async Task PopulateSamplesAsync(
        CreateExperimentViewModel model,
        CancellationToken cancellationToken)
    {
        model.AvailableSamples =
            await _limsApiClient.GetSamplesByLaboratoryAsync(
                model.LaboratoryId,
                cancellationToken);
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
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
