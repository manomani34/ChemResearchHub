
using ChemResearchHub.Application.Users.Interfaces;
using ChemResearchHub.Web.Authorization.Services;
using ChemResearchHub.Web.Models.Lims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ChemResearchHub.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class LaboratoriesController : Controller
{
    private readonly ILimsApiClient _limsApiClient;
    private readonly ILogger<LaboratoriesController> _logger;

    private readonly IUserService _userService;

    public LaboratoriesController(
     ILimsApiClient limsApiClient,
     IUserService userService,
     ILogger<LaboratoriesController> logger)
    {
        _limsApiClient = limsApiClient;
        _userService = userService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        try
        {
            var laboratories =
                await _limsApiClient.GetLaboratoriesAsync(
                    cancellationToken);

            return View(
                new LaboratoriesIndexViewModel(laboratories));
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                "LIMS API returned status code {StatusCode} while loading laboratories.",
                exception.StatusCode);

            var message = exception.StatusCode switch
            {
                StatusCodes.Status401Unauthorized =>
                    "احراز هویت ارتباط با سامانه LIMS ناموفق بود.",

                StatusCodes.Status403Forbidden =>
                    "حساب کاربری دسترسی مشاهده فهرست آزمایشگاه‌ها را ندارد.",

                _ =>
                    "دریافت اطلاعات آزمایشگاه‌ها از سامانه LIMS با خطا مواجه شد."
            };

            return View(
                new LaboratoriesIndexViewModel([], message));
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "Could not connect to LIMS API.");

            return View(
                new LaboratoriesIndexViewModel(
                    [],
                    "ارتباط با سامانه LIMS برقرار نشد. لطفاً بعداً دوباره تلاش کنید."));
        }
        catch (TaskCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(exception, "LIMS API request timed out.");

            return View(
                new LaboratoriesIndexViewModel(
                    [],
                    "زمان انتظار برای دریافت اطلاعات از سامانه LIMS به پایان رسید."));
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(
                exception,
                "Could not create LIMS access token.");

            return View(
                new LaboratoriesIndexViewModel(
                    [],
                    "ایجاد مجوز دسترسی به سامانه LIMS امکان‌پذیر نیست."));
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(
                exception,
                "LIMS API configuration or response is invalid.");

            return View(
                new LaboratoriesIndexViewModel(
                    [],
                    "تنظیمات ارتباط با سامانه LIMS صحیح نیست یا پاسخ دریافتی معتبر نیست."));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create(
    CancellationToken cancellationToken)
    {
        var model = new CreateLaboratoryViewModel();

        await PopulateAvailableManagersAsync(
            model,
            cancellationToken);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateLaboratoryViewModel model,
        CancellationToken cancellationToken)
    {
        await PopulateAvailableManagersAsync(
            model,
            cancellationToken);

        var selectedManagerExists = model.AvailableManagers.Any(
            manager => manager.Value == model.InitialManagerUserId);

        if (!selectedManagerExists)
        {
            ModelState.AddModelError(
                nameof(model.InitialManagerUserId),
                "مدیر انتخاب‌شده معتبر نیست یا حساب کاربری او فعال نیست.");
        }

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            model.Name = model.Name.Trim();
            model.Code = model.Code.Trim().ToUpperInvariant();

            model.Description = string.IsNullOrWhiteSpace(model.Description)
                ? null
                : model.Description.Trim();

            model.InitialManagerUserId =
                model.InitialManagerUserId.Trim();

            await _limsApiClient.CreateLaboratoryAsync(
                model,
                cancellationToken);

            TempData["SuccessMessage"] =
                "آزمایشگاه با موفقیت ثبت شد.";

            return RedirectToAction(nameof(Index));
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                "LIMS API returned status code {StatusCode} while creating a laboratory.",
                exception.StatusCode);

            switch (exception.StatusCode)
            {
                case StatusCodes.Status400BadRequest:
                    ModelState.AddModelError(
                        string.Empty,
                        "اطلاعات واردشده توسط سامانه LIMS پذیرفته نشد. لطفاً اطلاعات را بررسی کنید.");
                    break;

                case StatusCodes.Status401Unauthorized:
                    ModelState.AddModelError(
                        string.Empty,
                        "احراز هویت ارتباط با سامانه LIMS ناموفق بود.");
                    break;

                case StatusCodes.Status403Forbidden:
                    ModelState.AddModelError(
                        string.Empty,
                        "دسترسی لازم برای ثبت آزمایشگاه وجود ندارد.");
                    break;

                case StatusCodes.Status409Conflict:
                    ModelState.AddModelError(
                        nameof(model.Code),
                        "آزمایشگاهی با این کد قبلاً ثبت شده است.");
                    break;

                default:
                    ModelState.AddModelError(
                        string.Empty,
                        "ثبت آزمایشگاه در سامانه LIMS با خطا مواجه شد.");
                    break;
            }

            return View(model);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Could not connect to LIMS API while creating a laboratory.");

            ModelState.AddModelError(
                string.Empty,
                "ارتباط با سامانه LIMS برقرار نشد. لطفاً دوباره تلاش کنید.");

            return View(model);
        }
        catch (TaskCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                exception,
                "LIMS API request timed out while creating a laboratory.");

            ModelState.AddModelError(
                string.Empty,
                "زمان انتظار برای ارتباط با سامانه LIMS به پایان رسید.");

            return View(model);
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(
                exception,
                "Could not create LIMS access token.");

            ModelState.AddModelError(
                string.Empty,
                "ایجاد مجوز دسترسی به سامانه LIMS امکان‌پذیر نیست.");

            return View(model);
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(
                exception,
                "LIMS API configuration or response is invalid.");

            ModelState.AddModelError(
                string.Empty,
                "تنظیمات ارتباط با سامانه LIMS صحیح نیست.");

            return View(model);
        }
    }

    private async Task PopulateAvailableManagersAsync(
        CreateLaboratoryViewModel model,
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

    [HttpGet]
    public async Task<IActionResult> Details(Guid id,
                                             CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return BadRequest();

        try
        {
            var laboratory =
                await _limsApiClient.GetLaboratoryDetailsAsync(
                    id,
                    cancellationToken);

            if (laboratory is null)
                return NotFound();

            return View(laboratory);
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                "LIMS API returned status code {StatusCode} while loading laboratory {LaboratoryId}.",
                exception.StatusCode,
                id);

            var message = exception.StatusCode switch
            {
                StatusCodes.Status401Unauthorized =>
                    "احراز هویت ارتباط با سامانه LIMS ناموفق بود.",

                StatusCodes.Status403Forbidden =>
                    "دسترسی مشاهده جزئیات این آزمایشگاه وجود ندارد.",

                _ =>
                    "دریافت اطلاعات آزمایشگاه با خطا مواجه شد."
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
                "Could not connect to LIMS API while loading laboratory {LaboratoryId}.",
                id);

            return View(new LaboratoryDetailsViewModel
            {
                Id = id,
                ErrorMessage = "ارتباط با سامانه LIMS برقرار نشد."
            });
        }
        catch (TaskCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                exception,
                "LIMS API request timed out while loading laboratory {LaboratoryId}.",
                id);

            return View(new LaboratoryDetailsViewModel
            {
                Id = id,
                ErrorMessage = "زمان انتظار برای دریافت اطلاعات به پایان رسید."
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(
                exception,
                "Could not create LIMS access token.");

            return View(new LaboratoryDetailsViewModel
            {
                Id = id,
                ErrorMessage = "ایجاد مجوز دسترسی به سامانه LIMS امکان‌پذیر نیست."
            });
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(
                exception,
                "LIMS API configuration or response is invalid.");

            return View(new LaboratoryDetailsViewModel
            {
                Id = id,
                ErrorMessage = "پاسخ دریافتی از سامانه LIMS معتبر نیست."
            });
        }
    }


    [HttpGet]
    public async Task<IActionResult> Edit(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return BadRequest();

        try
        {
            var laboratory =
                await _limsApiClient.GetLaboratoryDetailsAsync(
                    id,
                    cancellationToken);

            if (laboratory is null)
                return NotFound();

            var model = new EditLaboratoryViewModel
            {
                Id = laboratory.Id,
                Name = laboratory.Name,
                Code = laboratory.Code,
                Description = laboratory.Description
            };

            return View(model);
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                "LIMS API returned status code {StatusCode} while loading laboratory {LaboratoryId} for editing.",
                exception.StatusCode,
                id);

            if (exception.StatusCode == StatusCodes.Status404NotFound)
                return NotFound();

            TempData["ErrorMessage"] =
                exception.StatusCode switch
                {
                    StatusCodes.Status401Unauthorized =>
                        "احراز هویت ارتباط با سامانه LIMS ناموفق بود.",

                    StatusCodes.Status403Forbidden =>
                        "دسترسی لازم برای مشاهده این آزمایشگاه وجود ندارد.",

                    _ =>
                        "دریافت اطلاعات آزمایشگاه برای ویرایش با خطا مواجه شد."
                };

            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Could not connect to LIMS API while loading laboratory {LaboratoryId} for editing.",
                id);

            TempData["ErrorMessage"] =
                "ارتباط با سامانه LIMS برقرار نشد.";

            return RedirectToAction(nameof(Index));
        }
        catch (TaskCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                exception,
                "LIMS API request timed out while loading laboratory {LaboratoryId} for editing.",
                id);

            TempData["ErrorMessage"] =
                "زمان انتظار برای دریافت اطلاعات به پایان رسید.";

            return RedirectToAction(nameof(Index));
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(
                exception,
                "Could not create LIMS access token.");

            TempData["ErrorMessage"] =
                "ایجاد مجوز دسترسی به سامانه LIMS امکان‌پذیر نیست.";

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(
                exception,
                "LIMS API configuration or response is invalid.");

            TempData["ErrorMessage"] =
                "پاسخ دریافتی از سامانه LIMS معتبر نیست.";

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditLaboratoryViewModel model,
                                          CancellationToken cancellationToken)
    {
        if (model.Id == Guid.Empty)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        model.Name = model.Name.Trim();
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Description = string.IsNullOrWhiteSpace(model.Description)
            ? null
            : model.Description.Trim();

        try
        {
            await _limsApiClient.UpdateLaboratoryAsync(
                model.Id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] =
                "اطلاعات آزمایشگاه با موفقیت ویرایش شد.";

            return RedirectToAction(
                nameof(Details),
                new { id = model.Id });
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                "LIMS API returned status code {StatusCode} while updating laboratory {LaboratoryId}.",
                exception.StatusCode,
                model.Id);

            switch (exception.StatusCode)
            {
                case StatusCodes.Status400BadRequest:
                    ModelState.AddModelError(
                        string.Empty,
                        "اطلاعات واردشده توسط سامانه LIMS پذیرفته نشد. لطفاً اطلاعات را بررسی کنید.");
                    break;

                case StatusCodes.Status401Unauthorized:
                    ModelState.AddModelError(
                        string.Empty,
                        "احراز هویت ارتباط با سامانه LIMS ناموفق بود.");
                    break;

                case StatusCodes.Status403Forbidden:
                    ModelState.AddModelError(
                        string.Empty,
                        "دسترسی لازم برای ویرایش آزمایشگاه وجود ندارد.");
                    break;

                case StatusCodes.Status404NotFound:
                    return NotFound();

                case StatusCodes.Status409Conflict:
                    ModelState.AddModelError(
                        nameof(model.Code),
                        "آزمایشگاه دیگری با این کد ثبت شده است.");
                    break;

                default:
                    ModelState.AddModelError(
                        string.Empty,
                        "ویرایش اطلاعات آزمایشگاه در سامانه LIMS با خطا مواجه شد.");
                    break;
            }

            return View(model);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Could not connect to LIMS API while updating laboratory {LaboratoryId}.",
                model.Id);

            ModelState.AddModelError(
                string.Empty,
                "ارتباط با سامانه LIMS برقرار نشد. لطفاً دوباره تلاش کنید.");

            return View(model);
        }
        catch (TaskCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                exception,
                "LIMS API request timed out while updating laboratory {LaboratoryId}.",
                model.Id);

            ModelState.AddModelError(
                string.Empty,
                "زمان انتظار برای ارتباط با سامانه LIMS به پایان رسید.");

            return View(model);
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(
                exception,
                "Could not create LIMS access token.");

            ModelState.AddModelError(
                string.Empty,
                "ایجاد مجوز دسترسی به سامانه LIMS امکان‌پذیر نیست.");

            return View(model);
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(
                exception,
                "LIMS API configuration is invalid while updating laboratory {LaboratoryId}.",
                model.Id);

            ModelState.AddModelError(
                string.Empty,
                "تنظیمات ارتباط با سامانه LIMS صحیح نیست.");

            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMember(
    Guid id,
    AddLaboratoryMemberViewModel model,
    CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] =
                ModelState.Values
                    .SelectMany(x => x.Errors)
                    .Select(x => x.ErrorMessage)
                    .FirstOrDefault()
                ?? "اطلاعات عضو معتبر نیست.";

            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            model.UserId = model.UserId.Trim();

            // Validate target user in ChemResearchHub.
            var user = await _userService.GetByIdAsync(
                model.UserId,
                cancellationToken);

            if (user is null)
            {
                TempData["ErrorMessage"] =
                    "کاربر موردنظر در سامانه ChemResearchHub وجود ندارد.";

                return RedirectToAction(nameof(Details), new { id });
            }

            if (!user.IsActive)
            {
                TempData["ErrorMessage"] =
                    "امکان افزودن کاربر غیرفعال به آزمایشگاه وجود ندارد.";

                return RedirectToAction(nameof(Details), new { id });
            }

            await _limsApiClient.AddLaboratoryMemberAsync(
                id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] =
                $"کاربر {user.FullName} با موفقیت به آزمایشگاه اضافه شد.";
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                "LIMS API returned status code {StatusCode} while adding member to laboratory {LaboratoryId}.",
                exception.StatusCode,
                id);

            TempData["ErrorMessage"] = exception.StatusCode switch
            {
                StatusCodes.Status400BadRequest =>
                    "اطلاعات واردشده برای افزودن عضو معتبر نیست.",

                StatusCodes.Status401Unauthorized =>
                    "احراز هویت ارتباط با سامانه LIMS ناموفق بود.",

                StatusCodes.Status403Forbidden =>
                    "شما مجوز افزودن عضو به این آزمایشگاه را ندارید.",

                StatusCodes.Status404NotFound =>
                    "آزمایشگاه موردنظر پیدا نشد.",

                StatusCodes.Status409Conflict =>
                    "این کاربر قبلاً عضو آزمایشگاه شده است.",

                _ =>
                    "افزودن عضو به آزمایشگاه با خطا مواجه شد."
            };
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Could not connect to LIMS API while adding member to laboratory {LaboratoryId}.",
                id);

            TempData["ErrorMessage"] =
                "ارتباط با سامانه LIMS برقرار نشد.";
        }
        catch (TaskCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                exception,
                "LIMS API request timed out while adding member to laboratory {LaboratoryId}.",
                id);

            TempData["ErrorMessage"] =
                "زمان انتظار برای افزودن عضو به پایان رسید.";
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(
                exception,
                "Could not create LIMS access token.");

            TempData["ErrorMessage"] =
                "ایجاد مجوز دسترسی به سامانه LIMS امکان‌پذیر نیست.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeMemberRole(
    Guid id,
    string userId,
    ChangeLaboratoryMemberRoleViewModel model,
    CancellationToken cancellationToken)
    {
        if (id == Guid.Empty || string.IsNullOrWhiteSpace(userId))
            return BadRequest();

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] =
                ModelState.Values
                    .SelectMany(x => x.Errors)
                    .Select(x => x.ErrorMessage)
                    .FirstOrDefault()
                ?? "نقش انتخاب‌شده معتبر نیست.";

            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            await _limsApiClient.ChangeLaboratoryMemberRoleAsync(
                id,
                userId.Trim(),
                model,
                cancellationToken);

            TempData["SuccessMessage"] =
                "نقش عضو با موفقیت تغییر کرد.";
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                "LIMS API returned status code {StatusCode} while changing member role in laboratory {LaboratoryId}.",
                exception.StatusCode,
                id);

            TempData["ErrorMessage"] = exception.StatusCode switch
            {
                StatusCodes.Status400BadRequest =>
                    "نقش انتخاب‌شده یا درخواست تغییر نقش معتبر نیست.",

                StatusCodes.Status401Unauthorized =>
                    "احراز هویت ارتباط با سامانه LIMS ناموفق بود.",

                StatusCodes.Status403Forbidden =>
                    "دسترسی لازم برای مدیریت اعضای آزمایشگاه وجود ندارد.",

                StatusCodes.Status404NotFound =>
                    "آزمایشگاه یا عضو موردنظر پیدا نشد.",

                StatusCodes.Status409Conflict =>
                    "تغییر نقش با وضعیت فعلی آزمایشگاه امکان‌پذیر نیست.",

                _ =>
                    "تغییر نقش عضو با خطا مواجه شد."
            };
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Could not connect to LIMS API while changing member role in laboratory {LaboratoryId}.",
                id);

            TempData["ErrorMessage"] =
                "ارتباط با سامانه LIMS برقرار نشد.";
        }
        catch (TaskCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                exception,
                "LIMS API request timed out while changing member role in laboratory {LaboratoryId}.",
                id);

            TempData["ErrorMessage"] =
                "زمان انتظار برای ارتباط با سامانه LIMS به پایان رسید.";
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(
                exception,
                "Could not create LIMS access token.");

            TempData["ErrorMessage"] =
                "ایجاد مجوز دسترسی به سامانه LIMS امکان‌پذیر نیست.";
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(
                exception,
                "LIMS API configuration is invalid while changing member role.");

            TempData["ErrorMessage"] =
                "تنظیمات ارتباط با سامانه LIMS صحیح نیست.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(
    Guid id,
    ChangeLaboratoryStatusViewModel model,
    CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] =
                "وضعیت انتخاب‌شده معتبر نیست.";

            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            await _limsApiClient.ChangeLaboratoryStatusAsync(
                id,
                model,
                cancellationToken);

            TempData["SuccessMessage"] = model.Status switch
            {
                1 => "آزمایشگاه با موفقیت فعال شد.",
                2 => "آزمایشگاه با موفقیت غیرفعال شد.",
                _ => "وضعیت آزمایشگاه با موفقیت تغییر کرد."
            };
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                "LIMS API returned status code {StatusCode} while changing status of laboratory {LaboratoryId}.",
                exception.StatusCode,
                id);

            TempData["ErrorMessage"] = exception.StatusCode switch
            {
                StatusCodes.Status400BadRequest =>
                    "وضعیت انتخاب‌شده یا درخواست تغییر وضعیت معتبر نیست.",

                StatusCodes.Status401Unauthorized =>
                    "احراز هویت ارتباط با سامانه LIMS ناموفق بود.",

                StatusCodes.Status403Forbidden =>
                    "دسترسی لازم برای تغییر وضعیت آزمایشگاه وجود ندارد.",

                StatusCodes.Status404NotFound =>
                    "آزمایشگاه موردنظر پیدا نشد.",

                StatusCodes.Status409Conflict =>
                    "تغییر وضعیت این آزمایشگاه با وضعیت فعلی آن امکان‌پذیر نیست.",

                _ =>
                    "تغییر وضعیت آزمایشگاه با خطا مواجه شد."
            };
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Could not connect to LIMS API while changing status of laboratory {LaboratoryId}.",
                id);

            TempData["ErrorMessage"] =
                "ارتباط با سامانه LIMS برقرار نشد.";
        }
        catch (TaskCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                exception,
                "LIMS API request timed out while changing status of laboratory {LaboratoryId}.",
                id);

            TempData["ErrorMessage"] =
                "زمان انتظار برای ارتباط با سامانه LIMS به پایان رسید.";
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(
                exception,
                "Could not create LIMS access token.");

            TempData["ErrorMessage"] =
                "ایجاد مجوز دسترسی به سامانه LIMS امکان‌پذیر نیست.";
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(
                exception,
                "LIMS API configuration is invalid while changing laboratory status.");

            TempData["ErrorMessage"] =
                "تنظیمات ارتباط با سامانه LIMS صحیح نیست.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveMember(
        Guid id,
        string userId,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty || string.IsNullOrWhiteSpace(userId))
            return BadRequest();

        try
        {
            await _limsApiClient.RemoveLaboratoryMemberAsync(
                id,
                userId,
                cancellationToken);

            TempData["SuccessMessage"] =
                "عضو با موفقیت از آزمایشگاه حذف شد.";
        }
        catch (LimsApiException exception)
        {
            _logger.LogWarning(
                "LIMS API returned status code {StatusCode} while removing member from laboratory {LaboratoryId}.",
                exception.StatusCode,
                id);

            TempData["ErrorMessage"] = exception.StatusCode switch
            {
                StatusCodes.Status400BadRequest =>
                    "درخواست حذف عضو معتبر نیست.",

                StatusCodes.Status401Unauthorized =>
                    "احراز هویت ارتباط با سامانه LIMS ناموفق بود.",

                StatusCodes.Status403Forbidden =>
                    "دسترسی لازم برای مدیریت اعضای آزمایشگاه وجود ندارد.",

                StatusCodes.Status404NotFound =>
                    "آزمایشگاه یا عضو موردنظر پیدا نشد.",

                StatusCodes.Status409Conflict =>
                    "حذف این عضو با وضعیت فعلی آزمایشگاه امکان‌پذیر نیست.",

                _ =>
                    "حذف عضو از آزمایشگاه با خطا مواجه شد."
            };
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Could not connect to LIMS API while removing member from laboratory {LaboratoryId}.",
                id);

            TempData["ErrorMessage"] =
                "ارتباط با سامانه LIMS برقرار نشد.";
        }
        catch (TaskCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                exception,
                "LIMS API request timed out while removing member from laboratory {LaboratoryId}.",
                id);

            TempData["ErrorMessage"] =
                "زمان انتظار برای ارتباط با سامانه LIMS به پایان رسید.";
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(
                exception,
                "Could not create LIMS access token.");

            TempData["ErrorMessage"] =
                "ایجاد مجوز دسترسی به سامانه LIMS امکان‌پذیر نیست.";
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(
                exception,
                "LIMS API configuration is invalid while removing member.");

            TempData["ErrorMessage"] =
                "تنظیمات ارتباط با سامانه LIMS صحیح نیست.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

}

public sealed class LaboratoriesIndexViewModel
{
    public IReadOnlyCollection<LaboratoryListItemViewModel> Laboratories
    {
        get;
    }

    public string? ErrorMessage { get; }

    public int TotalCount => Laboratories.Count;

    public LaboratoriesIndexViewModel(
        IReadOnlyCollection<LaboratoryListItemViewModel> laboratories,
        string? errorMessage = null)
    {
        Laboratories = laboratories;
        ErrorMessage = errorMessage;
    }
}
