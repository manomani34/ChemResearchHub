
using ChemResearchHub.Infrastructure.Identity;
using ChemResearchHub.Web.Authorization.Permissions;
using ChemResearchHub.Web.Authorization.Services;
using ChemResearchHub.Web.Models.Lims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ChemResearchHub.Web.Areas.Laboratory.Controllers;

[Area("Laboratory")]
[Authorize]
public sealed class LaboratoriesController : Controller
{
    private readonly ILimsApiClient _limsApiClient;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<LaboratoriesController> _logger;

    public LaboratoriesController(
        ILimsApiClient limsApiClient,
        UserManager<ApplicationUser> userManager,
        ILogger<LaboratoriesController> logger)
    {
        _limsApiClient = limsApiClient;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = "Permission:Laboratory.Laboratories.View")]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null || !user.IsActive)
            {
                return Challenge();
            }

            var laboratories =
                await _limsApiClient.GetMyLaboratoriesAsync(
                    user.Id,
                    cancellationToken);

            return View(new LaboratoryDashboardViewModel
            {
                Laboratories = laboratories
            });
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                exception,
                "LIMS returned HTTP {StatusCode} while retrieving the current user's laboratories.",
                exception.StatusCode);

            var message = exception.StatusCode switch
            {
                StatusCodes.Status401Unauthorized =>
                    "احراز هویت برای ارتباط با سرویس آزمایشگاه ناموفق بود.",

                StatusCodes.Status403Forbidden =>
                    "شما مجوز مشاهده آزمایشگاه‌ها را ندارید.",

                _ =>
                    "در دریافت فهرست آزمایشگاه‌ها خطایی رخ داده است."
            };

            return View(new LaboratoryDashboardViewModel
            {
                ErrorMessage = message
            });
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Could not communicate with LIMS while retrieving the current user's laboratories.");

            return View(new LaboratoryDashboardViewModel
            {
                ErrorMessage = "ارتباط با سرویس آزمایشگاه برقرار نشد."
            });
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(
                exception,
                "LIMS returned an invalid response while retrieving the current user's laboratories.");

            return View(new LaboratoryDashboardViewModel
            {
                ErrorMessage = "پاسخ دریافتی از سرویس آزمایشگاه معتبر نیست."
            });
        }
    }

    [HttpGet]
    [Authorize(Policy = "Permission:Laboratory.Laboratories.View")]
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
            var laboratory =
                await _limsApiClient.GetLaboratoryDetailsAsync(
                    id,
                    cancellationToken);

            if (laboratory is null)
            {
                return NotFound();
            }

            return View(laboratory);
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                exception,
                "LIMS returned HTTP {StatusCode} while retrieving laboratory {LaboratoryId}.",
                exception.StatusCode,
                id);

            var message = exception.StatusCode switch
            {
                StatusCodes.Status403Forbidden =>
                    "امکان مشاهده اطلاعات این آزمایشگاه وجود ندارد.",

                StatusCodes.Status401Unauthorized =>
                    "احراز هویت برای ارتباط با سرویس آزمایشگاه ناموفق بود.",

                _ =>
                    "در دریافت اطلاعات آزمایشگاه خطایی رخ داده است."
            };

            return View(new LaboratoryDetailsViewModel
            {
                Id = id,
                ErrorMessage = message
            });
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Could not communicate with LIMS for laboratory {LaboratoryId}.",
                id);

            return View(new LaboratoryDetailsViewModel
            {
                Id = id,
                ErrorMessage = "ارتباط با سرویس آزمایشگاه برقرار نشد."
            });
        }
    }
}
