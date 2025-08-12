using Abis.Shell.Domain.Entities;

namespace Abis.Shell.Data.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    IQueryable<User> GetAll();

}