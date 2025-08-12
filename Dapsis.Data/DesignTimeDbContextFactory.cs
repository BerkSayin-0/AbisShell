using Dapsis.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dapsis.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DapsisDbContext>
    {
        public DapsisDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DapsisDbContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CourseAppDb;Trusted_Connection=True;");
            return new DapsisDbContext(optionsBuilder.Options);
        }
    }
    
}

