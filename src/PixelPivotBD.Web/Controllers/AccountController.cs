using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PixelPivotBD.Application.Interfaces;
using PixelPivotBD.Infrastructure.Identity;
using PixelPivotBD.Web.Models;

namespace PixelPivotBD.Web.Controllers;

/// <summary>Sign-in, sign-out and password management for admin panel accounts.</summary>
[Route("account")]
public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILandingPageService _landing;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ILandingPageService landing,
        ILogger<AccountController> logger)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _landing = landing;
        _logger = logger;
    }

    [HttpGet("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(string? returnUrl, CancellationToken ct)
    {
        if (User.Identity?.IsAuthenticated == true)
            return LocalRedirect(returnUrl ?? "/admin");

        ViewData["Settings"] = await _landing.GetSettingsAsync(ct);
        ViewData["ReturnUrl"] = returnUrl;

        return View(new LoginViewModel());
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl, CancellationToken ct)
    {
        ViewData["Settings"] = await _landing.GetSettingsAsync(ct);
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);

        // A disabled account must not reveal that it exists — same message as a bad password.
        if (user is null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            user.LastLoginUtc = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Administrator {Email} signed in.", model.Email);

            return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) ? "/admin" : returnUrl);
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning("Account {Email} is locked out.", model.Email);
            ModelState.AddModelError(string.Empty,
                "This account is temporarily locked after too many failed attempts. Try again in 15 minutes.");
            return View(model);
        }

        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet("access-denied")]
    public async Task<IActionResult> AccessDenied(CancellationToken ct)
    {
        ViewData["Settings"] = await _landing.GetSettingsAsync(ct);
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    [HttpGet("change-password")]
    [Authorize(Roles = AppRoles.AdminOrEditor)]
    public async Task<IActionResult> ChangePassword(CancellationToken ct)
    {
        ViewData["Settings"] = await _landing.GetSettingsAsync(ct);
        return View(new ChangePasswordViewModel());
    }

    [HttpPost("change-password")]
    [Authorize(Roles = AppRoles.AdminOrEditor)]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model, CancellationToken ct)
    {
        ViewData["Settings"] = await _landing.GetSettingsAsync(ct);

        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // Refresh the cookie so the security stamp change does not sign the user out.
        await _signInManager.RefreshSignInAsync(user);

        TempData["Success"] = "Your password has been changed.";
        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }
}
