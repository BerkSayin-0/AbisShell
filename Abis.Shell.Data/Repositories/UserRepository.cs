using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Abis.Shell.Data.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AbisDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);
    }
    public IQueryable<User> GetAll()
    {
        return _context.Users.AsQueryable();
    }

}
