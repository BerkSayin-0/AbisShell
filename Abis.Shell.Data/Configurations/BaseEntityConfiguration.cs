using Abis.Shell.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Abis.Shell.Data.Configurations
{
    public class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.CreateDate)
                   .HasColumnType("timestamp without time zone");

            builder.Property(x => x.ModifyDate)
                   .HasColumnType("timestamp without time zone");
        }
    }
}
