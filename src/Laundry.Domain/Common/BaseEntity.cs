namespace Laundry.Domain.Common;

/// <summary>
/// Marks an entity whose rows are hidden instead of physically removed.
/// Apply this only to aggregate roots / main tables; detail tables cascade with their parent.
/// </summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}

/// <summary>
/// Audit columns shared by every persisted entity. Audit values are maintained by the DbContext.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }
}

/// <summary>
/// Base type for main tables that keep history after deletion.
/// </summary>
public abstract class SoftDeletableEntity : BaseEntity, ISoftDeletable
{
    public bool IsDeleted { get; set; }
}
