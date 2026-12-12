
using System.Net;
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
public sealed class InstrumentsController : Controller
{
    private static readonly string[] InstrumentTypes =
    [
        "nmrSpectrometer",
        "massSpectrometer",
        "chromatograph",
        "spectrophotometer",
        "microscope",
        "centrifuge",
        "balance",
        "phMeter",
        "thermalAnalyzer",
        "other"
    ];

    private static readonly string[] MaintenanceTypes =
    [
        "preventive",
        "corrective",
        "calibration",
        "inspection"
    ];

    private readonly ILimsApiClient _limsApiClient;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<InstrumentsController> _logger;

    public InstrumentsController(
        ILimsApiClient limsApiClient,
        UserManager<ApplicationUser> userManager,
        ILogger<InstrumentsController> logger)
    {
        _limsApiClient = limsApiClient;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        Guid? laboratoryId,
        CancellationToken cancellationToken)
    {
        try
        {
            var laboratories = await _limsApiClient.GetLaboratoriesAsync(
                cancellationToken);

            IReadOnlyCollection<InstrumentViewModel> instruments = [];

            if (laboratoryId.HasValue)
            {
                if (laboratoryId.Value == Guid.Empty ||
                    !laboratories.Any(x => x.Id == laboratoryId.Value))
                {
                    return NotFound();
                }

                instruments = await _limsApiClient.GetInstrumentsByLaboratoryAsync(
                    laboratoryId.Value,
                    cancellationToken);
            }

            var model = new InstrumentsIndexViewModel
            {
                Laboratories = laboratories,
                Instruments = instruments,
                LaboratoryId = laboratoryId
            };

            return View(model);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load instruments.");

            return View(new InstrumentsIndexViewModel
            {
                ErrorMessage = GetErrorMessage(
                    ex,
                    "دریافت اطلاعات تجهیزات با خطا مواجه شد.")
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create(
        CancellationToken cancellationToken)
    {
        try
        {
            var laboratories = await _limsApiClient.GetLaboratoriesAsync(
                cancellationToken);

            var model = new RegisterInstrumentViewModel
            {
                AvailableLaboratories = laboratories
            };

            SetInstrumentTypes();

            return View(model);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load laboratories for instrument registration.");

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت فهرست آزمایشگاه‌ها با خطا مواجه شد.");

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    RegisterInstrumentViewModel inputModel,
    CancellationToken cancellationToken)
    {
        inputModel.InstrumentCode = inputModel.InstrumentCode?.Trim() ?? string.Empty;
        inputModel.Name = inputModel.Name?.Trim() ?? string.Empty;
        inputModel.Type = NormalizeEnumValue(inputModel.Type);

        if (!IsValidEnumValue(inputModel.Type, InstrumentTypes))
        {
            ModelState.AddModelError(
                nameof(inputModel.Type),
                "نوع تجهیز انتخاب‌شده معتبر نیست.");
        }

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
            {
                SetInstrumentTypes();
                return View(inputModel);
            }

            await _limsApiClient.RegisterInstrumentAsync(
                inputModel,
                cancellationToken);

            TempData["SuccessMessage"] = "تجهیز با موفقیت ثبت شد.";

            return RedirectToAction(
                nameof(Index),
                new { laboratoryId = inputModel.LaboratoryId });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to register instrument.");

            ModelState.AddModelError(
                string.Empty,
                GetErrorMessage(ex, "ثبت تجهیز با خطا مواجه شد."));

            try
            {
                inputModel.AvailableLaboratories =
                    await _limsApiClient.GetLaboratoriesAsync(cancellationToken);
            }
            catch (Exception reloadException) when (IsIntegrationException(reloadException))
            {
                _logger.LogError(
                    reloadException,
                    "Failed to reload laboratories after instrument registration error.");
            }

            SetInstrumentTypes();

            return View(inputModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        try
        {
            var instrument = await _limsApiClient.GetInstrumentDetailsAsync(
                id,
                cancellationToken);

            if (instrument is null)
            {
                return NotFound();
            }

            return View(instrument);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load instrument {InstrumentId}.", id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت جزئیات تجهیز با خطا مواجه شد.");

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        try
        {
            var instrument = await _limsApiClient.GetInstrumentDetailsAsync(
                id,
                cancellationToken);

            if (instrument is null)
            {
                return NotFound();
            }

            var model = new UpdateInstrumentViewModel
            {
                Name = instrument.Name,
                Type = instrument.Type,
                Manufacturer = instrument.Manufacturer,
                Model = instrument.Model,
                SerialNumber = instrument.SerialNumber,
                Location = instrument.Location,
                Description = instrument.Description
            };

            ViewBag.InstrumentId = id;
            SetInstrumentTypes();

            return View(model);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load instrument for editing.");

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت اطلاعات تجهیز با خطا مواجه شد.");

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
    Guid id,
    UpdateInstrumentViewModel inputModel,
    CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        inputModel.Name = inputModel.Name?.Trim() ?? string.Empty;
        inputModel.Type = NormalizeEnumValue(inputModel.Type);

        if (!IsValidEnumValue(inputModel.Type, InstrumentTypes))
        {
            ModelState.AddModelError(
                nameof(inputModel.Type),
                "نوع تجهیز انتخاب‌شده معتبر نیست.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.InstrumentId = id;
            SetInstrumentTypes();
            return View(inputModel);
        }

        try
        {
            await _limsApiClient.UpdateInstrumentAsync(
                id,
                inputModel,
                cancellationToken);

            TempData["SuccessMessage"] = "اطلاعات تجهیز با موفقیت ویرایش شد.";

            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to update instrument {InstrumentId}.", id);

            ModelState.AddModelError(
                string.Empty,
                GetErrorMessage(ex, "ویرایش اطلاعات تجهیز با خطا مواجه شد."));

            ViewBag.InstrumentId = id;
            SetInstrumentTypes();

            return View(inputModel);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> MarkInUse(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteInstrumentCommandAsync(
            id,
            () => _limsApiClient.MarkInstrumentInUseAsync(id, cancellationToken),
            "تجهیز با موفقیت در وضعیت استفاده قرار گرفت.",
            "تغییر وضعیت تجهیز به در حال استفاده با خطا مواجه شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> MarkAvailable(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteInstrumentCommandAsync(
            id,
            () => _limsApiClient.MarkInstrumentAvailableAsync(id, cancellationToken),
            "تجهیز با موفقیت آزاد شد.",
            "آزادسازی تجهیز با خطا مواجه شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ScheduleMaintenance(
        Guid id,
        ScheduleInstrumentMaintenanceViewModel model,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        model.Type = NormalizeEnumValue(model.Type);

        if (!IsValidEnumValue(model.Type, MaintenanceTypes))
        {
            ModelState.AddModelError(
                nameof(model.Type),
                "نوع تعمیر و نگهداری معتبر نیست.");
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "اطلاعات برنامه تعمیر و نگهداری معتبر نیست.";
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null)
            {
                return Challenge();
            }

            await _limsApiClient.ScheduleInstrumentMaintenanceAsync(
                id,
                model,
                user.Id,
                cancellationToken);

            TempData["SuccessMessage"] =
                "برنامه تعمیر و نگهداری با موفقیت ثبت شد.";
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to schedule maintenance for instrument {InstrumentId}.",
                id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "ثبت برنامه تعمیر و نگهداری با خطا مواجه شد.");
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteMaintenance(
        Guid id,
        Guid maintenanceId,
        CompleteInstrumentMaintenanceViewModel model,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty || maintenanceId == Guid.Empty)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "اطلاعات تکمیل تعمیر معتبر نیست.";
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null)
            {
                return Challenge();
            }

            await _limsApiClient.CompleteInstrumentMaintenanceAsync(
                id,
                maintenanceId,
                model,
                user.Id,
                cancellationToken);

            TempData["SuccessMessage"] =
                "عملیات تعمیر و نگهداری با موفقیت تکمیل شد.";
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to complete maintenance {MaintenanceId} for instrument {InstrumentId}.",
                maintenanceId,
                id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "تکمیل تعمیر و نگهداری با خطا مواجه شد.");
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkOutOfService(
        Guid id,
        MarkInstrumentOutOfServiceViewModel model,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "دلیل خارج کردن تجهیز از سرویس معتبر نیست.";
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            await _limsApiClient.MarkInstrumentOutOfServiceAsync(
                id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] =
                "تجهیز با موفقیت از سرویس خارج شد.";
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(
                ex,
                "Failed to mark instrument {InstrumentId} out of service.",
                id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "خارج کردن تجهیز از سرویس با خطا مواجه شد.");
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> RestoreService(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteInstrumentCommandAsync(
            id,
            () => _limsApiClient.RestoreInstrumentServiceAsync(id, cancellationToken),
            "تجهیز با موفقیت به سرویس بازگشت.",
            "بازگرداندن تجهیز به سرویس با خطا مواجه شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Retire(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteInstrumentCommandAsync(
            id,
            () => _limsApiClient.RetireInstrumentAsync(id, cancellationToken),
            "تجهیز با موفقیت بازنشسته شد.",
            "بازنشسته کردن تجهیز با خطا مواجه شد.");
    }

    private async Task<IActionResult> ExecuteInstrumentCommandAsync(
        Guid id,
        Func<Task> command,
        string successMessage,
        string errorMessage)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        try
        {
            await command();
            TempData["SuccessMessage"] = successMessage;
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Instrument operation failed for {InstrumentId}.", id);

            TempData["ErrorMessage"] = GetErrorMessage(ex, errorMessage);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private void SetInstrumentTypes()
    {
        ViewBag.InstrumentTypes = InstrumentTypes
            .Select(x => new SelectListItem(
                GetInstrumentTypeLabel(x),
                x))
            .ToList();

        ViewBag.MaintenanceTypes = MaintenanceTypes
            .Select(x => new SelectListItem(
                GetMaintenanceTypeLabel(x),
                x))
            .ToList();
    }

    private static string GetInstrumentTypeLabel(string value)
    {
        return value switch
        {
            "nmrSpectrometer" => "طیف‌سنج تشدید مغناطیسی هسته‌ای (NMR)",
            "massSpectrometer" => "طیف‌سنج جرمی",
            "chromatograph" => "کروماتوگراف",
            "spectrophotometer" => "اسپکتروفتومتر",
            "microscope" => "میکروسکوپ",
            "centrifuge" => "سانتریفیوژ",
            "balance" => "ترازوی آزمایشگاهی",
            "phMeter" => "pH متر",
            "thermalAnalyzer" => "آنالیزور حرارتی",
            "other" => "سایر",
            _ => value
        };
    }

    private static string GetMaintenanceTypeLabel(string value)
    {
        return value switch
        {
            "preventive" => "پیشگیرانه",
            "corrective" => "اصلاحی",
            "calibration" => "کالیبراسیون",
            "inspection" => "بازرسی",
            _ => value
        };
    }

    private static string NormalizeEnumValue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        value = value.Trim();

        return char.ToLowerInvariant(value[0]) + value[1..];
    }

    private static bool IsValidEnumValue(
        string value,
        IReadOnlyCollection<string> allowedValues)
    {
        return allowedValues.Contains(value, StringComparer.OrdinalIgnoreCase);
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
                apiException.StatusCode == (int)HttpStatusCode.BadRequest =>
                    "اطلاعات ارسال‌شده معتبر نیست یا قوانین عملیاتی LIMS اجازه انجام این عملیات را نمی‌دهند.",

            LimsApiException apiException when
                apiException.StatusCode == (int)HttpStatusCode.Unauthorized =>
                    "اعتبار دسترسی به سامانه LIMS تأیید نشد.",

            LimsApiException apiException when
                apiException.StatusCode == (int)HttpStatusCode.Forbidden =>
                    "دسترسی لازم برای انجام این عملیات وجود ندارد.",

            LimsApiException apiException when
                apiException.StatusCode == (int)HttpStatusCode.NotFound =>
                    "تجهیز یا منبع درخواستی پیدا نشد.",

            LimsApiException apiException when
                apiException.StatusCode == (int)HttpStatusCode.Conflict =>
                    "این عملیات با وضعیت فعلی تجهیز سازگار نیست.",

            LimsApiException apiException when
                apiException.StatusCode >= 500 =>
                    "سامانه LIMS در حال حاضر قادر به انجام درخواست نیست.",

            HttpRequestException =>
                "ارتباط با سامانه LIMS برقرار نشد.",

            TaskCanceledException =>
                "مهلت دریافت پاسخ از سامانه LIMS به پایان رسید.",

            UnauthorizedAccessException =>
                "دسترسی لازم برای انجام این عملیات وجود ندارد.",

            InvalidOperationException =>
                "عملیات در وضعیت فعلی قابل انجام نیست.",

            _ => fallback
        };
    }
}
