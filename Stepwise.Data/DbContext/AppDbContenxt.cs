using Microsoft.EntityFrameworkCore;
using Stepwise.Common.Entities;
using Stepwise.Data.Entities;

namespace Stepwise.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // DbSet
    public DbSet<CompanyApplication> Applications => Set<CompanyApplication>();
    public DbSet<ContactInfo> ContactInfos => Set<ContactInfo>();
    public DbSet<CompanyInfo> CompanyInfos => Set<CompanyInfo>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<Address> Addresses => Set<Address>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        ApplySoftDeleteFilter(modelBuilder);

        ConfigureApplication(modelBuilder);
        ConfigureContactInfo(modelBuilder);
        ConfigureCompanyInfo(modelBuilder);
        ConfigurePartner(modelBuilder);
        ConfigureAddress(modelBuilder);
    }

    private static void ConfigureApplication(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompanyApplication>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.ProcessId)
                  .IsUnique();

            entity.Property(x => x.Status).IsRequired();
            entity.Property(x => x.CurrentStep).IsRequired();
            
            entity.HasMany(a => a.Partners).WithOne(p => p.Application);

        });
    }

    private static void ConfigureContactInfo(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ContactInfo>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x=>x.Application)
                  .WithOne(a => a.ContactInfo)
                  .HasForeignKey<ContactInfo>(x => x.ApplicationId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(x => x.Email).IsRequired();
            entity.Property(x => x.PhoneNumber).IsRequired();
        });
    }

    private static void ConfigureCompanyInfo(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompanyInfo>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Application)
                  .WithOne(a => a.CompanyInfo)
                  .HasForeignKey<CompanyInfo>(x => x.ApplicationId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(x => x.IdentityNumber).IsRequired();
            entity.Property(x => x.CompanyName).IsRequired();
            entity.Property(x => x.Iban).IsRequired();
        });
    }

    private static void ConfigurePartner(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Partner>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x=>x.Application)
                  .WithMany(a => a.Partners)
                  .HasForeignKey(x => x.ApplicationId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.Property(x => x.IdentityNumber).IsRequired();
            entity.Property(x => x.Name).IsRequired();
            entity.Property(x => x.SharePercentage).IsRequired();
        });
    }

    private static void ConfigureAddress(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x=>x.Application)
                  .WithOne(a => a.Address)
                  .HasForeignKey<Address>(x => x.ApplicationId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(x => x.City).IsRequired();
            entity.Property(x => x.FullAddress).IsRequired();
        });
    }
    
    //SoftDelete
    
    private static void ApplySoftDeleteFilter(ModelBuilder modelBuilder)
    {
        var entityTypes = modelBuilder.Model
            .GetEntityTypes()
            .Where(t => t.ClrType.BaseType != null &&
                        t.ClrType.BaseType.IsGenericType &&
                        t.ClrType.BaseType.GetGenericTypeDefinition() == typeof(BaseEntity<>));

        foreach (var entityType in entityTypes)
        {
            var method = typeof(AppDbContext)
                .GetMethod(nameof(SetSoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                .MakeGenericMethod(entityType.ClrType);

            method.Invoke(null, new object[] { modelBuilder });
        }
    }

    private static void SetSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : BaseEntity<Guid>
    {
        modelBuilder.Entity<TEntity>()
            .HasQueryFilter(e => e.IsActive);
    }
}
