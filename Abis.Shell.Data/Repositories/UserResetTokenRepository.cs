using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Abis.Shell.Data.Repositories;

public class UserResetTokenRepository : Repository<UserResetToken>, IUserResetTokenRepository
{
    public UserResetTokenRepository(AbisDbContext context) : base(context)
    {
    }

    public async Task<UserResetToken?> GetValidTokenAsync(string token)
    {
        return await _context.UserResetTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == token && t.ExpireDate > DateTime.UtcNow);
    }
}