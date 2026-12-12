
using System.Security.Claims;
using ChemResearchHub.Application.LaboratoryCreationRequests.Exceptions;
using ChemResearchHub.Application.LaboratoryCreationRequests.Interfaces;
using ChemResearchHub.Application.Users.Interfaces;
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;
using ChemResearchHub.Web.Areas.User.Models.LaboratoryCreationRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ChemResearchHub.Web.Areas.User.Controllers;

[Area("User")]
[Authorize]
[Route("User/LaboratoryCreationRequests")]
public sealed class LaboratoryCreationRequestsController : Controller
{
    private readonly ILaboratoryCreationRequestService _requestService;
    private readonly IUserService _userService;

    public LaboratoryCreationRequestsController(
        ILaboratoryCreationRequestService requestService,
        IUserService userService)
    {
        _requestService = requestService;
        _userService = userService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException();

    [HttpGet("")]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var requests = await _requestService.GetMyRequestsAsync(
            CurrentUserId,
            cancellationToken);

        var model = new LaboratoryCreationRequestIndexViewModel
        {
            Requests = requests
        };

        return View(
            "~/Areas/User/Views/LaboratoryCreationRequests/Index.cshtml",
            model);
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create(
        CancellationToken cancellationToken)
    {
        var model = new LaboratoryCreationRequestFormViewModel();

        await PopulateAvailableManagersAsync(model, cancellationToken);

        return View(
            "~/Areas/User/Views/LaboratoryCreationRequests/Create.cshtml",
            model);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        LaboratoryCreationRequestFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateAvailableManagersAsync(model, cancellationToken);

            return View(
                "~/Areas/User/Views/LaboratoryCreationRequests/Create.cshtml",
                model);
        }

        try
        {
            var requestId = await _requestService.CreateDraftAsync(
                model.Name,
                model.Code,
                model.Description,
                model.InitialManagerUserId,
                CurrentUserId,
                cancellationToken);

            TempData["SuccessMessage"] = "پیش‌نویس درخواست با موفقیت ایجاد شد.";

            return RedirectToAction(nameof(Details), new { id = requestId });
        }
        catch (Exception ex) when (
            ex is InvalidOperationException or ArgumentException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            await PopulateAvailableManagersAsync(model, cancellationToken);

            return View(
                "~/Areas/User/Views/LaboratoryCreationRequests/Create.cshtml",
                model);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var details = await _requestService.GetDetailsAsync(
            id,
            CurrentUserId,
            isAdmin: false,
            cancellationToken);

        if (details is null)
            return NotFound();

        var model = new LaboratoryCreationRequestDetailsViewModel
        {
            Request = details.Request,
            History = details.History
        };

        return View(
            "~/Areas/User/Views/LaboratoryCreationRequests/Details.cshtml",
            model);
    }

    [HttpGet("{id:int}/Edit")]
    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        var details = await _requestService.GetDetailsAsync(
            id,
            CurrentUserId,
            isAdmin: false,
            cancellationToken);

        if (details is null)
            return NotFound();

        if (details.Request.Status is not (
            LaboratoryCreationRequestStatus.Draft or
            LaboratoryCreationRequestStatus.ChangesRequested))
        {
            return BadRequest("این درخواست در وضعیت قابل ویرایش نیست.");
        }

        var model = new LaboratoryCreationRequestFormViewModel
        {
            Id = details.Request.Id,
            Name = details.Request.Name,
            Code = details.Request.Code,
            Description = details.Request.Description,
            InitialManagerUserId = details.Request.InitialManagerUserId,
            RowVersion = Convert.ToBase64String(details.Request.RowVersion)
        };

        await PopulateAvailableManagersAsync(model, cancellationToken);

        return View(
            "~/Areas/User/Views/LaboratoryCreationRequests/Edit.cshtml",
            model);
    }

    [HttpPost("{id:int}/Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        LaboratoryCreationRequestFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
            return BadRequest();

        if (!TryDecodeRowVersion(model.RowVersion, out var rowVersion) ||
    rowVersion is null)
        {
            ModelState.AddModelError(
                string.Empty,
                "اطلاعات نسخه درخواست معتبر نیست. صفحه را مجدداً بارگذاری کنید.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateAvailableManagersAsync(model, cancellationToken);

            return View(
                "~/Areas/User/Views/LaboratoryCreationRequests/Edit.cshtml",
                model);
        }

        try
        {
            var updated = await _requestService.UpdateDraftAsync(
                id,
                model.Name,
                model.Code,
                model.Description,
                model.InitialManagerUserId,
                CurrentUserId,
                rowVersion!,
                cancellationToken);

            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] = "اطلاعات درخواست با موفقیت ویرایش شد.";

            return RedirectToAction(nameof(Details), new { id });
        }
        catch (LaboratoryRequestConcurrencyException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (Exception ex) when (
            ex is InvalidOperationException or ArgumentException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        await PopulateAvailableManagersAsync(model, cancellationToken);

        return View(
            "~/Areas/User/Views/LaboratoryCreationRequests/Edit.cshtml",
            model);
    }

    [HttpPost("{id:int}/Submit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(
        int id,
        string? rowVersion,
        CancellationToken cancellationToken)
    {
        if (!TryDecodeRowVersion(rowVersion, out var expectedRowVersion))
        {
            TempData["ErrorMessage"] =
                "اطلاعات نسخه درخواست معتبر نیست. صفحه را مجدداً بارگذاری کنید.";

            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var submitted = await _requestService.SubmitAsync(
                id,
                CurrentUserId,
                expectedRowVersion!,
                cancellationToken);

            if (!submitted)
                return NotFound();

            TempData["SuccessMessage"] =
                "درخواست با موفقیت برای بررسی ارسال شد.";
        }
        catch (LaboratoryRequestConcurrencyException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (Exception ex) when (
            ex is InvalidOperationException or ArgumentException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost("{id:int}/Cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(
        int id,
        string? rowVersion,
        CancellationToken cancellationToken)
    {
        if (!TryDecodeRowVersion(rowVersion, out var expectedRowVersion))
        {
            TempData["ErrorMessage"] =
                "اطلاعات نسخه درخواست معتبر نیست. صفحه را مجدداً بارگذاری کنید.";

            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var cancelled = await _requestService.CancelAsync(
                id,
                CurrentUserId,
                expectedRowVersion!,
                cancellationToken);

            if (!cancelled)
                return NotFound();

            TempData["SuccessMessage"] = "درخواست با موفقیت لغو شد.";
        }
        catch (LaboratoryRequestConcurrencyException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (Exception ex) when (
            ex is InvalidOperationException or ArgumentException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateAvailableManagersAsync(
        LaboratoryCreationRequestFormViewModel model,
        CancellationToken cancellationToken)
    {
        var users = await _userService.GetActiveUsersAsync(
            cancellationToken);

        model.AvailableManagers = users
            .Select(user => new SelectListItem
            {
                Value = user.Id,
                Text = string.IsNullOrWhiteSpace(user.Email)
                    ? user.FullName
                    : $"{user.FullName} ({user.Email})"
            })
            .ToList();
    }

    private static bool TryDecodeRowVersion(
        string? value,
        out byte[]? rowVersion)
    {
        rowVersion = null;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        try
        {
            var decoded = Convert.FromBase64String(value);

            if (decoded.Length == 0)
                return false;

            rowVersion = decoded;
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
