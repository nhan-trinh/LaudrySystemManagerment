namespace Laundry.Domain.Common;

/// <summary>
/// Marks an entity whose rows are hidden instead of physically removed.
/// </summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}

/// <summary>
/// Base type for every persisted aggregate/entity. Audit values are maintained by the DbContext.
/// </summary>
public abstract class BaseEntity : ISoftDeletable
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
}
