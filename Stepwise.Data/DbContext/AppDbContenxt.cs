using Microsoft.EntityFrameworkCore;
using Stepwise.Data.Entities;

namespace Stepwise.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // DbSet
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<ContactInfo> ContactInfos => Set<ContactInfo>();
    public DbSet<CompanyInfo> CompanyInfos => Set<CompanyInfo>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<Address> Addresses => Set<Address>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureApplication(modelBuilder);
        ConfigureContactInfo(modelBuilder);
        ConfigureCompanyInfo(modelBuilder);
        ConfigurePartner(modelBuilder);
        ConfigureAddress(modelBuilder);
    }

    private static void ConfigureApplication(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.ProcessId)
                  .IsUnique();

            entity.Property(x => x.Status).IsRequired();
            entity.Property(x => x.CurrentStep).IsRequired();
        });
    }

    private static void ConfigureContactInfo(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ContactInfo>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne<Application>()
                  .WithOne()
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

            entity.HasOne<Application>()
                  .WithOne()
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

            entity.HasOne<Application>()
                  .WithMany()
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

            entity.HasOne<Application>()
                  .WithOne()
                  .HasForeignKey<Address>(x => x.ApplicationId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(x => x.Province).IsRequired();
            entity.Property(x => x.FullAddress).IsRequired();
        });
    }
}
