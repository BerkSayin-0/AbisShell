using Abis.Shell.Domain.Entities.Common;

namespace Abis.Shell.Domain.Entities;

public class UserResetToken : BaseEntity
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpireDate { get; set; }

    public User? User { get; set; } // Navigation property
}

