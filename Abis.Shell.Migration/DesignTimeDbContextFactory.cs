using Abis.Shell.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Abis.Shell.Migration;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AbisDbContext>
{
    public AbisDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<AbisDbContext>();
        optionsBuilder.UseNpgsql(
            config.GetConnectionString("DefaultConnection"),
            b => b.MigrationsAssembly("Abis.Shell.Migration") // 🔥 Bu satır önemli!
        );

        return new AbisDbContext(optionsBuilder.Options);
    }
}
