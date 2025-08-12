namespace Abis.Shell.Domain.Entities.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? CreateUserId { get; set; }
    public DateTime CreateDate { get; set; }
    public string? ModifyUserId { get; set; }
    public DateTime? ModifyDate { get; set; }
}
