using Abis.Shell.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Abis.Shell.Data.Configurations
{
    public class UsersConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // Mevcut DB adı "Users", o yüzden dokunmuyoruz
            builder.ToTable("Users");

            // Öneri: email unique ise
            // builder.HasIndex(x => x.Email).IsUnique();

            builder.Property(x => x.CreateDate)
                   .HasColumnType("timestamp without time zone");

            builder.Property(x => x.ModifyDate)
                   .HasColumnType("timestamp without time zone");

            builder.Property(x => x.BirthDate)
                   .HasColumnType("timestamp without time zone")
                   .IsRequired(false);

            builder.Property(x => x.LeaveDate)
                   .HasColumnType("timestamp without time zone")
                   .IsRequired(false);
        }
    }
}
