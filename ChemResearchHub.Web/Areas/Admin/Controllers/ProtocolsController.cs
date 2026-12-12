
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
public sealed class ProtocolsController : Controller
{
    private static readonly string[] ProtocolStepTypes =
    [
        "instruction",
        "measurement",
        "preparation",
        "safetyCheck",
        "decision",
        "documentation"
    ];

    private readonly ILimsApiClient _limsApiClient;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<ProtocolsController> _logger;

    public ProtocolsController(
        ILimsApiClient limsApiClient,
        UserManager<ApplicationUser> userManager,
        ILogger<ProtocolsController> logger)
    {
        _limsApiClient = limsApiClient;
        _userManager = userManager;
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
        try
        {
            var laboratories = await _limsApiClient.GetLaboratoriesAsync(
                cancellationToken);

            IReadOnlyCollection<ProtocolViewModel> protocols = [];

            if (laboratoryId.HasValue)
            {
                if (laboratoryId.Value == Guid.Empty ||
                    !laboratories.Any(x => x.Id == laboratoryId.Value))
                {
                    return NotFound();
                }

                protocols = await _limsApiClient.GetProtocolsByLaboratoryAsync(
                    laboratoryId.Value,
                    cancellationToken);
            }

            return View(new ProtocolIndexViewModel
            {
                Laboratories = laboratories,
                Protocols = protocols,
                LaboratoryId = laboratoryId
            });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load protocols.");

            return View(new ProtocolIndexViewModel
            {
                ErrorMessage = GetErrorMessage(
                    ex,
                    "دریافت اطلاعات پروتکل‌ها با خطا مواجه شد.")
            });
        }
    }

    // =========================================================
    // Create
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Create(
        CancellationToken cancellationToken)
    {
        try
        {
            var laboratories = await _limsApiClient.GetLaboratoriesAsync(
                cancellationToken);

            return View(new CreateProtocolViewModel
            {
                AvailableLaboratories = laboratories
            });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to load laboratories for protocol creation.");

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت فهرست آزمایشگاه‌ها با خطا مواجه شد.");

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateProtocolViewModel inputModel,
        CancellationToken cancellationToken)
    {
        inputModel.ProtocolCode =
            inputModel.ProtocolCode?.Trim() ?? string.Empty;

        inputModel.Name =
            inputModel.Name?.Trim() ?? string.Empty;

        inputModel.Description =
            inputModel.Description?.Trim();

        inputModel.Version =
            inputModel.Version?.Trim() ?? string.Empty;

        try
        {
            var laboratories = await _limsApiClient.GetLaboratoriesAsync(
                cancellationToken);

            inputModel.AvailableLaboratories = laboratories;

            if (!laboratories.Any(x => x.Id == inputModel.LaboratoryId))
            {
                ModelState.AddModelError(
                    nameof(inputModel.LaboratoryId),
                    "آزمایشگاه انتخاب‌شده معتبر نیست.");
            }

            if (!ModelState.IsValid)
                return View(inputModel);

            await _limsApiClient.CreateProtocolAsync(
      inputModel,
      cancellationToken);

            TempData["SuccessMessage"] =
                "پروتکل با موفقیت ایجاد شد.";

            return RedirectToAction(
                nameof(Index),
                new { laboratoryId = inputModel.LaboratoryId });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to create protocol.");

            ModelState.AddModelError(
                string.Empty,
                GetErrorMessage(ex, "ایجاد پروتکل با خطا مواجه شد."));

            try
            {
                inputModel.AvailableLaboratories =
                    await _limsApiClient.GetLaboratoriesAsync(
                        cancellationToken);
            }
            catch (Exception reloadException)
                when (IsIntegrationException(reloadException))
            {
                _logger.LogError(
                    reloadException,
                    "Failed to reload laboratories after protocol creation error.");
            }

            return View(inputModel);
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
            return NotFound();

        try
        {
            var protocol = await _limsApiClient.GetProtocolDetailsAsync(
                id,
                cancellationToken);

            if (protocol is null)
                return NotFound();

            return View(protocol);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to load protocol {ProtocolId}.",
                id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت جزئیات پروتکل با خطا مواجه شد.");

            return RedirectToAction(nameof(Index));
        }
    }

    // =========================================================
    // Edit Protocol
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> Edit(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return NotFound();

        try
        {
            var details = await _limsApiClient.GetProtocolDetailsAsync(
                id,
                cancellationToken);

            if (details is null)
                return NotFound();

            ViewBag.ProtocolId = id;
            ViewBag.ProtocolCode = details.Protocol.ProtocolCode;

            return View(new UpdateProtocolViewModel
            {
                Name = details.Protocol.Name,
                Description = details.Protocol.Description,
                Version = details.Protocol.Version ?? string.Empty
            });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to load protocol {ProtocolId} for editing.",
                id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت اطلاعات پروتکل برای ویرایش با خطا مواجه شد.");

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        Guid id,
        UpdateProtocolViewModel inputModel,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return NotFound();

        inputModel.Name = inputModel.Name?.Trim() ?? string.Empty;
        inputModel.Description = inputModel.Description?.Trim();
        inputModel.Version = inputModel.Version?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            ViewBag.ProtocolId = id;
            return View(inputModel);
        }

        try
        {
            await _limsApiClient.UpdateProtocolAsync(
                id,
                inputModel,
                cancellationToken);

            TempData["SuccessMessage"] =
                "اطلاعات پروتکل با موفقیت ویرایش شد.";

            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to update protocol {ProtocolId}.",
                id);

            ModelState.AddModelError(
                string.Empty,
                GetErrorMessage(ex, "ویرایش پروتکل با خطا مواجه شد."));

            ViewBag.ProtocolId = id;

            return View(inputModel);
        }
    }

    // =========================================================
    // Add Protocol Step
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> AddStep(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return NotFound();

        try
        {
            var protocol = await _limsApiClient.GetProtocolDetailsAsync(
                id,
                cancellationToken);

            if (protocol is null)
                return NotFound();

            ViewBag.Protocol = protocol.Protocol;

            SetProtocolStepTypes();

            return View(new ProtocolStepInputViewModel
            {
                Sequence = protocol.Steps.Count + 1,
                IsRequired = true
            });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to load protocol {ProtocolId} for adding a step.",
                id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت اطلاعات پروتکل با خطا مواجه شد.");

            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddStep(
        Guid id,
        ProtocolStepInputViewModel inputModel,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return NotFound();

        NormalizeStepInput(inputModel);

        if (!IsValidEnumValue(inputModel.Type, ProtocolStepTypes))
        {
            ModelState.AddModelError(
                nameof(inputModel.Type),
                "نوع مرحله انتخاب‌شده معتبر نیست.");
        }

        if (!ValidateStepRanges(inputModel))
        {
            ModelState.AddModelError(
                nameof(inputModel.MinimumValue),
                "مقادیر هدف و محدوده مجاز با یکدیگر سازگار نیستند.");
        }

        if (!ModelState.IsValid)
        {
            await ReloadProtocolForStepViewAsync(
                id,
                cancellationToken);

            SetProtocolStepTypes();

            return View(inputModel);
        }

        try
        {
            await _limsApiClient.AddProtocolStepAsync(
                id,
                inputModel,
                cancellationToken);

            TempData["SuccessMessage"] =
                "مرحله جدید با موفقیت به پروتکل اضافه شد.";

            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to add a step to protocol {ProtocolId}.",
                id);

            ModelState.AddModelError(
                string.Empty,
                GetErrorMessage(ex, "افزودن مرحله با خطا مواجه شد."));

            await ReloadProtocolForStepViewAsync(
                id,
                cancellationToken);

            SetProtocolStepTypes();

            return View(inputModel);
        }
    }

    // =========================================================
    // Edit Protocol Step
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> EditStep(
        Guid id,
        Guid stepId,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty || stepId == Guid.Empty)
            return NotFound();

        try
        {
            var protocol = await _limsApiClient.GetProtocolDetailsAsync(
                id,
                cancellationToken);

            if (protocol is null)
                return NotFound();

            var step = protocol.Steps.FirstOrDefault(
                x => x.Id == stepId);

            if (step is null)
                return NotFound();

            ViewBag.Protocol = protocol.Protocol;
            ViewBag.StepId = stepId;

            SetProtocolStepTypes();

            return View(new ProtocolStepInputViewModel
            {
                Sequence = step.Sequence,
                Title = step.Title,
                Instruction = step.Instruction,
                Type = step.Type,
                IsRequired = step.IsRequired,
                TargetValue = step.TargetValue,
                TargetUnit = step.TargetUnit,
                MinimumValue = step.MinimumValue,
                MaximumValue = step.MaximumValue,
                Notes = step.Notes
            });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to load protocol step {StepId}.",
                stepId);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت اطلاعات مرحله با خطا مواجه شد.");

            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditStep(
        Guid id,
        Guid stepId,
        ProtocolStepInputViewModel inputModel,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty || stepId == Guid.Empty)
            return NotFound();

        NormalizeStepInput(inputModel);

        if (!IsValidEnumValue(inputModel.Type, ProtocolStepTypes))
        {
            ModelState.AddModelError(
                nameof(inputModel.Type),
                "نوع مرحله انتخاب‌شده معتبر نیست.");
        }

        if (!ValidateStepRanges(inputModel))
        {
            ModelState.AddModelError(
                nameof(inputModel.MinimumValue),
                "مقادیر هدف و محدوده مجاز با یکدیگر سازگار نیستند.");
        }

        if (!ModelState.IsValid)
        {
            await ReloadProtocolForStepViewAsync(
                id,
                cancellationToken);

            ViewBag.StepId = stepId;
            SetProtocolStepTypes();

            return View(inputModel);
        }

        try
        {
            await _limsApiClient.UpdateProtocolStepAsync(
                id,
                stepId,
                inputModel,
                cancellationToken);

            TempData["SuccessMessage"] =
                "مرحله پروتکل با موفقیت ویرایش شد.";

            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to update protocol step {StepId}.",
                stepId);

            ModelState.AddModelError(
                string.Empty,
                GetErrorMessage(ex, "ویرایش مرحله با خطا مواجه شد."));

            await ReloadProtocolForStepViewAsync(
                id,
                cancellationToken);

            ViewBag.StepId = stepId;
            SetProtocolStepTypes();

            return View(inputModel);
        }
    }

    // =========================================================
    // Remove Protocol Step
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveStep(
        Guid id,
        Guid stepId,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty || stepId == Guid.Empty)
            return NotFound();

        try
        {
            await _limsApiClient.RemoveProtocolStepAsync(
                id,
                stepId,
                cancellationToken);

            TempData["SuccessMessage"] =
                "مرحله پروتکل با موفقیت حذف شد.";
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to remove protocol step {StepId}.",
                stepId);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "حذف مرحله پروتکل با خطا مواجه شد.");
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    // =========================================================
    // Protocol Status Operations
    // =========================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteProtocolCommandAsync(
            id,
            _limsApiClient.ActivateProtocolAsync,
            "پروتکل با موفقیت فعال شد.",
            "فعال‌سازی پروتکل با خطا مواجه شد.",
            cancellationToken);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Deprecate(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteProtocolCommandAsync(
            id,
            _limsApiClient.DeprecateProtocolAsync,
            "پروتکل با موفقیت منسوخ شد.",
            "منسوخ‌سازی پروتکل با خطا مواجه شد.",
            cancellationToken);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Archive(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteProtocolCommandAsync(
            id,
            _limsApiClient.ArchiveProtocolAsync,
            "پروتکل با موفقیت آرشیو شد.",
            "آرشیو پروتکل با خطا مواجه شد.",
            cancellationToken);
    }

    // =========================================================
    // Private Helpers
    // =========================================================

    private async Task<IActionResult> ExecuteProtocolCommandAsync(
        Guid id,
        Func<Guid, CancellationToken, Task> command,
        string successMessage,
        string errorMessage,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return NotFound();

        try
        {
            await command(id, cancellationToken);

            TempData["SuccessMessage"] = successMessage;
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Protocol operation failed for {ProtocolId}.",
                id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                errorMessage);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task ReloadProtocolForStepViewAsync(
        Guid protocolId,
        CancellationToken cancellationToken)
    {
        try
        {
            var protocol = await _limsApiClient.GetProtocolDetailsAsync(
                protocolId,
                cancellationToken);

            ViewBag.Protocol = protocol?.Protocol;
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to reload protocol {ProtocolId} for step view.",
                protocolId);
        }
    }

    private void SetProtocolStepTypes()
    {
        ViewBag.ProtocolStepTypes = ProtocolStepTypes
            .Select(x => new SelectListItem(
                GetProtocolStepTypeLabel(x),
                x))
            .ToList();
    }

    private static string GetProtocolStepTypeLabel(string type)
    {
        return type switch
        {
            "instruction" => "دستورالعمل",
            "measurement" => "اندازه‌گیری",
            "preparation" => "آماده‌سازی",
            "safetyCheck" => "بررسی ایمنی",
            "decision" => "تصمیم‌گیری",
            "documentation" => "مستندسازی",
            _ => type
        };
    }

    private static void NormalizeStepInput(
        ProtocolStepInputViewModel model)
    {
        model.Title = model.Title?.Trim() ?? string.Empty;

        model.Instruction =
            model.Instruction?.Trim() ?? string.Empty;

        model.Type = NormalizeEnumValue(model.Type);

        model.TargetUnit = model.TargetUnit?.Trim();

        model.Notes = model.Notes?.Trim();
    }

    private static bool ValidateStepRanges(
        ProtocolStepInputViewModel model)
    {
        if (model.MinimumValue.HasValue &&
            model.MaximumValue.HasValue &&
            model.MinimumValue.Value > model.MaximumValue.Value)
        {
            return false;
        }

        if (model.TargetValue.HasValue)
        {
            if (model.MinimumValue.HasValue &&
                model.TargetValue.Value < model.MinimumValue.Value)
            {
                return false;
            }

            if (model.MaximumValue.HasValue &&
                model.TargetValue.Value > model.MaximumValue.Value)
            {
                return false;
            }
        }

        return true;
    }

    private static string NormalizeEnumValue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        value = value.Trim();

        return char.ToLowerInvariant(value[0]) + value[1..];
    }

    private static bool IsValidEnumValue(
        string value,
        IReadOnlyCollection<string> allowedValues)
    {
        return allowedValues.Contains(
            value,
            StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsIntegrationException(Exception exception)
    {
        return exception is
            LimsApiException or
            HttpRequestException or
            TaskCanceledException or
            UnauthorizedAccessException or
            InvalidOperationException;
    }

    private static string GetErrorMessage(
        Exception exception,
        string fallback)
    {
        return exception switch
        {
            LimsApiException apiException when
                apiException.StatusCode == 400 =>
                    "اطلاعات ارسال‌شده معتبر نیست یا قوانین اعتبارسنجی LIMS را نقض می‌کند.",

            LimsApiException apiException when
                apiException.StatusCode == 401 =>
                    "احراز هویت برای ارتباط با سرویس LIMS ناموفق بود.",

            LimsApiException apiException when
                apiException.StatusCode == 403 =>
                    "دسترسی لازم برای انجام این عملیات در LIMS وجود ندارد.",

            LimsApiException apiException when
                apiException.StatusCode == 404 =>
                    "پروتکل یا منبع موردنظر در LIMS پیدا نشد.",

            LimsApiException apiException when
                apiException.StatusCode == 409 =>
                    "این عملیات با وضعیت فعلی پروتکل سازگار نیست یا با اطلاعات موجود تداخل دارد.",

            HttpRequestException =>
                "ارتباط با سرویس LIMS برقرار نشد.",

            TaskCanceledException =>
                "مهلت ارتباط با سرویس LIMS به پایان رسید.",

            _ => fallback
        };
    }
}
