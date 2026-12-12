
using System.Net;
using ChemResearchHub.Web.Authorization.Services;
using ChemResearchHub.Web.Models.Lims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ChemResearchHub.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class InventoryController : Controller
{
    private static readonly string[] InventoryTypes =
    [
        "chemical",
        "reagent",
        "solvent",
        "consumable",
        "referenceMaterial",
        "standard",
        "glassware",
        "other"
    ];

    private static readonly string[] InventoryStatuses =
    [
        "active",
        "inactive",
        "discontinued"
    ];

    private readonly ILimsApiClient _limsApiClient;
    private readonly ILogger<InventoryController> _logger;

    public InventoryController(
        ILimsApiClient limsApiClient,
        ILogger<InventoryController> logger)
    {
        _limsApiClient = limsApiClient;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        Guid? laboratoryId,
        string? status,
        string? type,
        CancellationToken cancellationToken)
    {
        try
        {
            var laboratories = await _limsApiClient.GetLaboratoriesAsync(
                cancellationToken);

            IReadOnlyCollection<InventoryItemViewModel> items = [];

            if (laboratoryId.HasValue)
            {
                if (laboratoryId.Value == Guid.Empty ||
                    !laboratories.Any(x => x.Id == laboratoryId.Value))
                {
                    return NotFound();
                }

                items = await _limsApiClient.GetInventoryByLaboratoryAsync(
                    laboratoryId.Value,
                    NormalizeEnumValue(status),
                    NormalizeEnumValue(type),
                    cancellationToken: cancellationToken);
            }

            var model = new InventoryIndexViewModel
            {
                Laboratories = laboratories,
                Items = items,
                LaboratoryId = laboratoryId,
                Status = status,
                Type = type
            };

            SetInventoryFilters();
            return View(model);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load inventory.");

            SetInventoryFilters();

            return View(new InventoryIndexViewModel
            {
                ErrorMessage = GetErrorMessage(
                    ex,
                    "دریافت اطلاعات انبار با خطا مواجه شد.")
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

            var model = new CreateInventoryItemViewModel
            {
                AvailableLaboratories = laboratories
            };

            SetInventoryTypes();
            return View(model);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load laboratories for inventory creation.");

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت فهرست آزمایشگاه‌ها با خطا مواجه شد.");

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateInventoryItemViewModel inputModel,
        CancellationToken cancellationToken)
    {
        inputModel.ItemCode = inputModel.ItemCode?.Trim() ?? string.Empty;
        inputModel.Name = inputModel.Name?.Trim() ?? string.Empty;
        inputModel.DefaultUnit = inputModel.DefaultUnit?.Trim() ?? string.Empty;
        inputModel.Type = NormalizeEnumValue(inputModel.Type);

        if (!IsValidEnumValue(inputModel.Type, InventoryTypes))
        {
            ModelState.AddModelError(
                nameof(inputModel.Type),
                "نوع قلم انتخاب‌شده معتبر نیست.");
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
                SetInventoryTypes();
                return View(inputModel);
            }

            await _limsApiClient.CreateInventoryItemAsync(
                inputModel,
                cancellationToken);

            TempData["SuccessMessage"] = "قلم انبار با موفقیت ثبت شد.";

            return RedirectToAction(
                nameof(Index),
                new { laboratoryId = inputModel.LaboratoryId });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to create inventory item.");

            ModelState.AddModelError(
                string.Empty,
                GetErrorMessage(ex, "ثبت قلم انبار با خطا مواجه شد."));

            try
            {
                inputModel.AvailableLaboratories =
                    await _limsApiClient.GetLaboratoriesAsync(cancellationToken);
            }
            catch (Exception reloadException) when (
                IsIntegrationException(reloadException))
            {
                _logger.LogError(
                    reloadException,
                    "Failed to reload laboratories after inventory creation error.");
            }

            SetInventoryTypes();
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
            var inventory = await _limsApiClient.GetInventoryItemDetailsAsync(
                id,
                cancellationToken);

            if (inventory is null)
            {
                return NotFound();
            }

            return View(inventory);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load inventory item {InventoryItemId}.", id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت جزئیات قلم انبار با خطا مواجه شد.");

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
            var inventory = await _limsApiClient.GetInventoryItemDetailsAsync(
                id,
                cancellationToken);

            if (inventory is null)
            {
                return NotFound();
            }

            var model = new UpdateInventoryItemViewModel
            {
                Name = inventory.Item.Name,
                Description = inventory.Item.Description,
                Type = inventory.Item.Type,
                CasNumber = inventory.Item.CasNumber,
                ChemicalFormula = inventory.Item.ChemicalFormula,
                MolecularWeight = inventory.Item.MolecularWeight,
                HazardClassification = inventory.Item.HazardClassification,
                SafetyDataSheetReference = inventory.Item.SafetyDataSheetReference,
                DefaultUnit = inventory.Item.DefaultUnit,
                MinimumStockLevel = inventory.Item.MinimumStockLevel
            };

            ViewBag.InventoryItemId = id;
            SetInventoryTypes();

            return View(model);
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to load inventory item for editing.");

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "دریافت اطلاعات قلم انبار با خطا مواجه شد.");

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        Guid id,
        UpdateInventoryItemViewModel inputModel,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        inputModel.Name = inputModel.Name?.Trim() ?? string.Empty;
        inputModel.DefaultUnit = inputModel.DefaultUnit?.Trim() ?? string.Empty;
        inputModel.Type = NormalizeEnumValue(inputModel.Type);

        if (!IsValidEnumValue(inputModel.Type, InventoryTypes))
        {
            ModelState.AddModelError(
                nameof(inputModel.Type),
                "نوع قلم انتخاب‌شده معتبر نیست.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.InventoryItemId = id;
            SetInventoryTypes();
            return View(inputModel);
        }

        try
        {
            await _limsApiClient.UpdateInventoryItemAsync(
                id,
                inputModel,
                cancellationToken);

            TempData["SuccessMessage"] = "اطلاعات قلم انبار با موفقیت ویرایش شد.";

            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to update inventory item {InventoryItemId}.", id);

            ModelState.AddModelError(
                string.Empty,
                GetErrorMessage(ex, "ویرایش قلم انبار با خطا مواجه شد."));

            ViewBag.InventoryItemId = id;
            SetInventoryTypes();

            return View(inputModel);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReceiveStock(
        Guid id,
        ReceiveInventoryStockViewModel model,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        NormalizeReceiveStockModel(model);

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "اطلاعات دریافت موجودی معتبر نیست.";
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            await _limsApiClient.ReceiveInventoryStockAsync(
                id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] = "موجودی جدید با موفقیت دریافت شد.";
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to receive inventory stock for {InventoryItemId}.", id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "ثبت موجودی دریافتی با خطا مواجه شد.");
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConsumeStock(
        Guid id,
        ConsumeInventoryStockViewModel model,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "اطلاعات مصرف موجودی معتبر نیست.";
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            await _limsApiClient.ConsumeInventoryStockAsync(
                id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] = "مصرف موجودی با موفقیت ثبت شد.";
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to consume inventory stock for {InventoryItemId}.", id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "ثبت مصرف موجودی با خطا مواجه شد.");
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustStock(
        Guid id,
        AdjustInventoryStockViewModel model,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        model.Reason = model.Reason?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "اطلاعات اصلاح موجودی معتبر نیست.";
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            await _limsApiClient.AdjustInventoryStockAsync(
                id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] = "اصلاح موجودی با موفقیت ثبت شد.";
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to adjust inventory stock for {InventoryItemId}.", id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "اصلاح موجودی با خطا مواجه شد.");
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuarantineLot(
        Guid id,
        Guid lotId,
        CancellationToken cancellationToken)
    {
        return await ExecuteInventoryCommandAsync(
            id,
            () => _limsApiClient.QuarantineInventoryLotAsync(
                id,
                lotId,
                cancellationToken),
            "سری ساخت با موفقیت قرنطینه شد.",
            "قرنطینه کردن سری ساخت با خطا مواجه شد.",
            cancellationToken,
            lotId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReleaseLot(
        Guid id,
        Guid lotId,
        CancellationToken cancellationToken)
    {
        return await ExecuteInventoryCommandAsync(
            id,
            () => _limsApiClient.ReleaseInventoryLotAsync(
                id,
                lotId,
                cancellationToken),
            "سری ساخت با موفقیت از قرنطینه خارج شد.",
            "آزادسازی سری ساخت با خطا مواجه شد.",
            cancellationToken,
            lotId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DisposeLot(
        Guid id,
        DisposeInventoryLotViewModel model,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        model.Reason = model.Reason?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "دلیل امحای سری ساخت معتبر نیست.";
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            await _limsApiClient.DisposeInventoryLotAsync(
                id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] = "امحای سری ساخت با موفقیت ثبت شد.";
        }
        catch (Exception ex) when (IsIntegrationException(ex))
        {
            _logger.LogError(ex, "Failed to dispose inventory lot for {InventoryItemId}.", id);

            TempData["ErrorMessage"] = GetErrorMessage(
                ex,
                "امحای سری ساخت با خطا مواجه شد.");
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteInventoryCommandAsync(
            id,
            () => _limsApiClient.DeactivateInventoryItemAsync(id, cancellationToken),
            "قلم انبار با موفقیت غیرفعال شد.",
            "غیرفعال کردن قلم انبار با خطا مواجه شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteInventoryCommandAsync(
            id,
            () => _limsApiClient.ReactivateInventoryItemAsync(id, cancellationToken),
            "قلم انبار با موفقیت فعال شد.",
            "فعال‌سازی قلم انبار با خطا مواجه شد.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Discontinue(
        Guid id,
        CancellationToken cancellationToken)
    {
        return ExecuteInventoryCommandAsync(
            id,
            () => _limsApiClient.DiscontinueInventoryItemAsync(id, cancellationToken),
            "قلم انبار با موفقیت از رده خارج شد.",
            "خارج کردن قلم انبار از رده با خطا مواجه شد.");
    }

    private async Task<IActionResult> ExecuteInventoryCommandAsync(
        Guid id,
        Func<Task> command,
        string successMessage,
        string errorMessage,
        CancellationToken cancellationToken = default,
        Guid? lotId = null)
    {
        if (id == Guid.Empty || (lotId.HasValue && lotId.Value == Guid.Empty))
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
            _logger.LogError(
                ex,
                "Inventory operation failed for item {InventoryItemId}.",
                id);

            TempData["ErrorMessage"] = GetErrorMessage(ex, errorMessage);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private void SetInventoryTypes()
    {
        ViewBag.InventoryTypes = InventoryTypes
            .Select(x => new SelectListItem(GetInventoryTypeLabel(x), x))
            .ToList();
    }

    private void SetInventoryFilters()
    {
        ViewBag.InventoryTypes = InventoryTypes
            .Select(x => new SelectListItem(GetInventoryTypeLabel(x), x))
            .ToList();

        ViewBag.InventoryStatuses = InventoryStatuses
            .Select(x => new SelectListItem(GetInventoryStatusLabel(x), x))
            .ToList();
    }

    private static void NormalizeReceiveStockModel(
        ReceiveInventoryStockViewModel model)
    {
        model.LotNumber = model.LotNumber?.Trim() ?? string.Empty;
        model.Unit = model.Unit?.Trim() ?? string.Empty;
        model.Supplier = model.Supplier?.Trim();
        model.Manufacturer = model.Manufacturer?.Trim();
        model.StorageLocation = model.StorageLocation?.Trim();
        model.StorageConditions = model.StorageConditions?.Trim();
        model.CertificateOfAnalysisNumber =
            model.CertificateOfAnalysisNumber?.Trim();
        model.ReferenceNumber = model.ReferenceNumber?.Trim();
        model.Notes = model.Notes?.Trim();
    }

    private static string GetInventoryTypeLabel(string value)
    {
        return value switch
        {
            "chemical" => "ماده شیمیایی",
            "reagent" => "معرف آزمایشگاهی",
            "solvent" => "حلال",
            "consumable" => "مواد و اقلام مصرفی",
            "referenceMaterial" => "ماده مرجع",
            "standard" => "استاندارد",
            "glassware" => "ظروف شیشه‌ای",
            "other" => "سایر",
            _ => value
        };
    }

    private static string GetInventoryStatusLabel(string value)
    {
        return value switch
        {
            "active" => "فعال",
            "inactive" => "غیرفعال",
            "discontinued" => "از رده خارج‌شده",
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
                    "قلم انبار یا سری ساخت درخواستی پیدا نشد.",

            LimsApiException apiException when
                apiException.StatusCode == (int)HttpStatusCode.Conflict =>
                    "این عملیات با وضعیت فعلی قلم انبار یا سری ساخت سازگار نیست.",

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

