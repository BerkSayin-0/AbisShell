using Abis.Shell.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Abis.Shell.Data.Configurations
{
    public class UserResetTokenConfiguration : IEntityTypeConfiguration<UserResetToken>
    {
        public void Configure(EntityTypeBuilder<UserResetToken> builder)
        {
            builder.HasIndex(x => x.Token).IsUnique();

            builder.Property(x => x.ExpireDate)
                   .HasColumnType("timestamp without time zone");

            // BaseEntity tarihleri için de garanti
            builder.Property(x => x.CreateDate)
                   .HasColumnType("timestamp without time zone");

            builder.Property(x => x.ModifyDate)
                   .HasColumnType("timestamp without time zone");
        }
    }
}
