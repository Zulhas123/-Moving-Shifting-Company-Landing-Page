using Microsoft.AspNetCore.Identity;

namespace PixelPivotBD.Infrastructure.Identity;

/// <summary>Admin panel account. Extends Identity with display fields shown in the top bar.</summary>
public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Designation { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginUtc { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>Role names used by <c>[Authorize(Roles = ...)]</c> across the admin area.</summary>
public static class AppRoles
{
    public const string Administrator = "Administrator";
    public const string Editor = "Editor";

    public const string AdminOrEditor = Administrator + "," + Editor;

    public static readonly string[] All = { Administrator, Editor };
}
