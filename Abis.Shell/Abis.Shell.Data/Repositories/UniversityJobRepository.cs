using Abis.Shell.Data;
using Abis.Shell.Data.Repositories;
using Abis.Shell.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class UniversityJobRepository : Repository<UniversityJob>, IUniversityJobRepository
{
    private readonly AbisDbContext _ctx;

    public UniversityJobRepository(AbisDbContext ctx) : base(ctx)
    {
        _ctx = ctx;
    }

    public async Task<IEnumerable<UniversityJob>> GetByUniversityIdAsync(int universityId) =>
        await _ctx.UniversityJobs
                  .Include(x => x.University)
                  .Where(x => x.UniversityId == universityId)
                  .ToListAsync();

    public async Task<IEnumerable<UniversityJob>> GetWithUniversityAsync() =>
        await _ctx.UniversityJobs
                  .Include(x => x.University)
                  .ToListAsync();
    public async Task<UniversityJob?> GetByIdAsync(int id)
    {
        return await _ctx.UniversityJobs
                         .Include(x => x.University) // Üniversite bilgisini dahil et
                         .FirstOrDefaultAsync(x => x.Id == id);
    }

}
