using Abis.Shell.Domain.Entities;

namespace Abis.Shell.Data.Interfaces;

public interface IUserResetTokenRepository : IRepository<UserResetToken>
{
    Task<UserResetToken?> GetValidTokenAsync(string token);
}