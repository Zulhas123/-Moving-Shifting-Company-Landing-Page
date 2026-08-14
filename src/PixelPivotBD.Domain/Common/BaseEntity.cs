namespace PixelPivotBD.Domain.Common;

/// <summary>
/// Base type for every persisted aggregate. Carries auditing, soft-delete and
/// display-ordering concerns so individual entities stay focused on their own data.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public string? UpdatedBy { get; set; }
}
