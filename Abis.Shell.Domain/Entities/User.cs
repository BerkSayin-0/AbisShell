using Abis.Shell.Domain.Entities.Common;

namespace Abis.Shell.Domain.Entities;

public class User : BaseEntity, ISoftDelete
{
    // Gerekli bilgiler
    public string UserName { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string? IdentityNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Phone { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;

    // Opsiyonel bilgiler
    public DateTime? LeaveDate { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? BirthPlace { get; set; }
    public string? WebAddress { get; set; }
    public string? Office { get; set; }

    public bool IsDeleted { get; set; }

    // Foreign Keys
    public int UserStateId { get; set; }
    public int UserTypeId { get; set; }
    public int? CountryId { get; set; }
    public int? GenderId { get; set; }

    // Navigation properties
    public Country? Country { get; set; }
    public Gender? Gender { get; set; }
    public UserState? UserState { get; set; }
    public UserType? UserType { get; set; }
}
