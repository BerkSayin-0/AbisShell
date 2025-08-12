using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;

namespace Abis.Shell.Data.Repositories;

public class TenantRepository : Repository<Tenant>, ITenantRepository
{
    public TenantRepository(AbisDbContext context) : base(context)
    {
    }
}