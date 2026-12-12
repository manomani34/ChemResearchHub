
using System.Security.Claims;
using ChemResearchHub.Application.LaboratoryCreationRequests.Exceptions;
using ChemResearchHub.Application.LaboratoryCreationRequests.Interfaces;
using ChemResearchHub.Domain.Entities.LaboratoryCreationRequest;
using ChemResearchHub.Web.Areas.Admin.Models.LaboratoryCreationRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemResearchHub.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
[Route("Admin/LaboratoryCreationRequests")]
public sealed class LaboratoryCreationRequestsController : Controller
{
    private readonly ILaboratoryCreationRequestService _requestService;

    public LaboratoryCreationRequestsController(
        ILaboratoryCreationRequestService requestService)
    {
        _requestService = requestService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException();

    [HttpGet("")]
    public async Task<IActionResult> Index(
        LaboratoryCreationRequestStatus? status,
        CancellationToken cancellationToken)
    {
        var requests = await _requestService.GetAllAsync(
            status,
            cancellationToken);

        var model = new LaboratoryCreationRequestIndexViewModel
        {
            SelectedStatus = status,
            Requests = requests
        };

        return View(
            "~/Areas/Admin/Views/LaboratoryCreationRequests/Index.cshtml",
            model);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var details = await _requestService.GetDetailsAsync(
            id,
            CurrentUserId,
            isAdmin: true,
            cancellationToken);

        if (details is null)
            return NotFound();

        var model = new LaboratoryCreationRequestDetailsViewModel
        {
            Request = details.Request,
            History = details.History
        };

        return View(
            "~/Areas/Admin/Views/LaboratoryCreationRequests/Details.cshtml",
            model);
    }

    [HttpPost("{id:int}/StartReview")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartReview(
        int id,
        string? rowVersion,
        CancellationToken cancellationToken)
    {
        if (!TryDecodeRowVersion(rowVersion, out var expectedRowVersion))
        {
            SetError("اطلاعات نسخه درخواست معتبر نیست. صفحه را مجدداً بارگذاری کنید.");
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var result = await _requestService.StartReviewAsync(
                id,
                CurrentUserId,
                expectedRowVersion!,
                cancellationToken);

            if (!result)
                return NotFound();

            TempData["SuccessMessage"] = "بررسی درخواست آغاز شد.";
        }
        catch (LaboratoryRequestConcurrencyException ex)
        {
            SetError(ex.Message);
        }
        catch (Exception ex) when (
            ex is InvalidOperationException or ArgumentException)
        {
            SetError(ex.Message);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost("{id:int}/RequestChanges")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestChanges(
        int id,
        string? comment,
        string? rowVersion,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(comment))
        {
            SetError("توضیحات اصلاح الزامی است.");
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!TryDecodeRowVersion(rowVersion, out var expectedRowVersion))
        {
            SetError("اطلاعات نسخه درخواست معتبر نیست. صفحه را مجدداً بارگذاری کنید.");
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var result = await _requestService.RequestChangesAsync(
                id,
                CurrentUserId,
                comment,
                expectedRowVersion!,
                cancellationToken);

            if (!result)
                return NotFound();

            TempData["SuccessMessage"] =
                "درخواست برای اصلاح به ثبت‌کننده بازگردانده شد.";
        }
        catch (LaboratoryRequestConcurrencyException ex)
        {
            SetError(ex.Message);
        }
        catch (Exception ex) when (
            ex is InvalidOperationException or ArgumentException)
        {
            SetError(ex.Message);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost("{id:int}/Approve")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(
        int id,
        string? rowVersion,
        CancellationToken cancellationToken)
    {
        if (!TryDecodeRowVersion(rowVersion, out var expectedRowVersion))
        {
            SetError("اطلاعات نسخه درخواست معتبر نیست. صفحه را مجدداً بارگذاری کنید.");
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var result = await _requestService.ApproveAsync(
                id,
                CurrentUserId,
                expectedRowVersion!,
                cancellationToken);

            if (!result)
                return NotFound();

            TempData["SuccessMessage"] =
                "درخواست تأیید شد. ایجاد آزمایشگاه در LIMS هنوز انجام نشده است.";
        }
        catch (LaboratoryRequestConcurrencyException ex)
        {
            SetError(ex.Message);
        }
        catch (Exception ex) when (
            ex is InvalidOperationException or ArgumentException)
        {
            SetError(ex.Message);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost("{id:int}/Reject")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(
        int id,
        string? reason,
        string? rowVersion,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            SetError("دلیل رد درخواست الزامی است.");
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!TryDecodeRowVersion(rowVersion, out var expectedRowVersion))
        {
            SetError("اطلاعات نسخه درخواست معتبر نیست. صفحه را مجدداً بارگذاری کنید.");
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var result = await _requestService.RejectAsync(
                id,
                CurrentUserId,
                reason,
                expectedRowVersion!,
                cancellationToken);

            if (!result)
                return NotFound();

            TempData["SuccessMessage"] = "درخواست با موفقیت رد شد.";
        }
        catch (LaboratoryRequestConcurrencyException ex)
        {
            SetError(ex.Message);
        }
        catch (Exception ex) when (
            ex is InvalidOperationException or ArgumentException)
        {
            SetError(ex.Message);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private void SetError(string message)
    {
        TempData["ErrorMessage"] = message;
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
