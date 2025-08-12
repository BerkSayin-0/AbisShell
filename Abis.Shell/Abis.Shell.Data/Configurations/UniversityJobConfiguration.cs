using Abis.Shell.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Abis.Shell.Data.Configurations
{
    public class UniversityJobConfiguration : IEntityTypeConfiguration<UniversityJob>
    {
        public void Configure(EntityTypeBuilder<UniversityJob> builder)
        {
            builder.Property(x => x.StartDate)
                   .HasColumnType("timestamp without time zone");

            builder.Property(x => x.EndDate)
                   .HasColumnType("timestamp without time zone");

            // BaseEntity tarihleri (Create/Modify) için de garanti
            builder.Property(x => x.CreateDate)
                   .HasColumnType("timestamp without time zone");

            builder.Property(x => x.ModifyDate)
                   .HasColumnType("timestamp without time zone");
        }
    }
}
