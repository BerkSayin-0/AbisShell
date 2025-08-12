using System.Linq.Expressions;
using Abis.Shell.Data.Configurations;          // ApplyConfigurationsFromAssembly için
using Abis.Shell.Domain.Entities;
using Abis.Shell.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace Abis.Shell.Data;

public class AbisDbContext : DbContext
{
    public AbisDbContext(DbContextOptions<AbisDbContext> options)
        : base(options)
    {
    }

    public DbSet<Country> Countries { get; set; }
    public DbSet<University> Universities { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserType> UserTypes { get; set; }
    public DbSet<UserState> UserStates { get; set; }
    public DbSet<Gender> Genders { get; set; }
    public DbSet<UserResetToken> UserResetTokens { get; set; }
    public DbSet<UniversityJob> UniversityJobs => Set<UniversityJob>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Tablo adları
        modelBuilder.Entity<Country>().ToTable("countries");
        modelBuilder.Entity<University>().ToTable("universities");
        modelBuilder.Entity<Tenant>().ToTable("tenants");

        // Configurations klasöründeki tüm IEntityTypeConfiguration<> sınıflarını yükle
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AbisDbContext).Assembly);

        // 🔹 BaseEntity miraslı tüm entity’ler için CreateDate / ModifyDate'leri timestamp without time zone yap
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var entity = modelBuilder.Entity(entityType.ClrType);

                entity.Property(nameof(BaseEntity.CreateDate))
                      .HasColumnType("timestamp without time zone");

                entity.Property(nameof(BaseEntity.ModifyDate))
                      .HasColumnType("timestamp without time zone");
            }
        }

        // Soft delete global filter (ISoftDelete uygulayan tüm entity'ler için)
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var filter = Expression.Lambda(
                    Expression.Equal(
                        Expression.Property(parameter, nameof(ISoftDelete.IsDeleted)),
                        Expression.Constant(false)
                    ),
                    parameter
                );
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
            }
        }

        // Bazı navigasyonları map etmiyorsan ignore et
        modelBuilder.Entity<Country>().Ignore(c => c.Universities);

        // UserResetToken -> User (opsiyonel FK)
        modelBuilder.Entity<UserResetToken>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .IsRequired(false);

        // --- Seed Data ---
        modelBuilder.Entity<Country>().HasData(
            new Country
            {
                Id = 1,
                NameTurkish = "Türkiye",
                NameEnglish = "Turkey",
                LegacyId = 100,
                IsoCountryCode = "TR",
                Iso3CountryCode = "TUR",
                DialCode = "+90",
                Currency = "TRY",
                Latitude = 39.9208M,
                Longitude = 32.8541M
            },
            new Country
            {
                Id = 2,
                NameTurkish = "Almanya",
                NameEnglish = "Germany",
                LegacyId = 101,
                IsoCountryCode = "DE",
                Iso3CountryCode = "DEU",
                DialCode = "+49",
                Currency = "EUR",
                Latitude = 52.5200M,
                Longitude = 13.4050M
            }
        );

        modelBuilder.Entity<UserType>().HasData(
            new UserType { Id = 1, Name = "Yönetici", Description = "Admin kullanıcı" },
            new UserType { Id = 2, Name = "Kullanıcı", Description = "Normal kullanıcı" }
        );

        modelBuilder.Entity<UserState>().HasData(
            new UserState { Id = 1, Name = "Aktif", Description = "Aktif kullanıcı" },
            new UserState { Id = 2, Name = "Pasif", Description = "Pasif kullanıcı" }
        );

        modelBuilder.Entity<Gender>().HasData(
            new Gender { Id = 1, Name = "Erkek" },
            new Gender { Id = 2, Name = "Kadın" },
            new Gender { Id = 3, Name = "Belirtmek İstemiyorum" }
        );

        base.OnModelCreating(modelBuilder);
    }

    public override int SaveChanges()
    {
        ApplyAuditInfo();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditInfo()
    {
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is BaseEntity &&
                        (e.State == EntityState.Added || e.State == EntityState.Modified));

        // UTC saati al, DB'ye Unspecified olarak yaz
        var nowUtc = DateTime.UtcNow;
        var nowForDb = DateTime.SpecifyKind(nowUtc, DateTimeKind.Unspecified);
        var currentUserId = "SYSTEM";

        foreach (var entry in entries)
        {
            var entity = (BaseEntity)entry.Entity;

            if (entry.State == EntityState.Added)
            {
                entity.CreateDate = nowForDb;
                entity.CreateUserId = currentUserId;
                entity.ModifyDate = nowForDb;
                entity.ModifyUserId = currentUserId;
            }
            else // Modified
            {
                entity.ModifyDate = nowForDb;
                entity.ModifyUserId = currentUserId;
            }
        }
    }


}

