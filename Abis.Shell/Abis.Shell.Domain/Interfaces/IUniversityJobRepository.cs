using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;

public interface IUniversityJobRepository : IRepository<UniversityJob>
{
    Task<IEnumerable<UniversityJob>> GetByUniversityIdAsync(int universityId);
    Task<IEnumerable<UniversityJob>> GetWithUniversityAsync();
    Task<UniversityJob?> GetByIdAsync(int id);

}
