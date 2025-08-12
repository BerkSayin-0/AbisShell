using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Abis.Shell.Data.Repositories;

public class UniversityRepository : Repository<University>, IUniversityRepository
{
    public UniversityRepository(AbisDbContext context) : base(context) { }

    public async Task<IEnumerable<University>> GetByCountryIdAsync(int countryId)
    {
        return await _dbSet.Where(u => u.CountryId == countryId && !u.IsDeleted).ToListAsync();
    }
}
