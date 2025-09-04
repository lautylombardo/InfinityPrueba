using cfotech.InfinityWizard.Infrastructure.Entities;
using cfotech.InfinityWizard.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace cfotech.InfinityWizard.Infrastructure.Context;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TenantUser> TenantUsers { get; set; }
    public virtual DbSet<Tenant> Tenants { get; set; }
    public virtual DbSet<Role> Roles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Name=LocalConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var converter = new ValueConverter<string, string>(
            v => CryptoHelper.Encrypt(v),
            v => CryptoHelper.Decrypt(v));

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var rowVersionProperty = entityType.FindProperty("RowVersion");
            if (rowVersionProperty != null)
            {
                rowVersionProperty.IsConcurrencyToken = true;
                rowVersionProperty.ValueGenerated = Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAddOrUpdate;
            }
        }

        modelBuilder.Entity<TenantUser>(entity =>
        {
            entity.ToTable("TenantUser");
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.Email).HasMaxLength(256).HasConversion(converter);
            entity.Property(e => e.GivenName).HasMaxLength(256).HasConversion(converter);
            entity.Property(e => e.FamilyName).HasMaxLength(256).HasConversion(converter);
            entity.Property(e => e.Username).HasMaxLength(256).HasConversion(converter);
            entity.Property(e => e.IpAddress).HasMaxLength(45).HasConversion(converter);
            entity.Property(e => e.IdToken).HasMaxLength(2048).HasConversion(converter);
            entity.Property(e => e.AccessToken).HasMaxLength(2048).HasConversion(converter);
            entity.Property(e => e.EspiresIn).HasMaxLength(50).HasConversion(converter);
            entity.Property(e => e.AzureClientId).HasMaxLength(256).HasConversion(converter);
            entity.Property(e => e.AzureTenantId).HasMaxLength(256).HasConversion(converter);
            entity.Property(e => e.Roles).HasMaxLength(2048).HasConversion(converter);

            entity.Property(e => e.Roles).HasMaxLength(512);

            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(256);
            entity.Property(e => e.LastModified).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedBy).HasMaxLength(256);

            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasIndex(e => e.Email, "IX_TenantUser_Email").IsUnique();

            entity.HasOne(d => d.Tenant)
                .WithMany(p => p.TenantUsers)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TenantUser_Tenant");

            entity.HasOne(d => d.Role)
                .WithMany(p => p.TenantUsers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TenantUser_Role");
        });

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("Tenant");
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.TenantCode).HasMaxLength(50);
            entity.Property(e => e.OrganizationName).HasMaxLength(256);
            entity.Property(e => e.LegalName).HasMaxLength(256);
            entity.Property(e => e.Tag).HasMaxLength(50);

            entity.Property(e => e.ContactName).HasMaxLength(256).HasConversion(converter);
            entity.Property(e => e.ContactEmail).HasMaxLength(256).HasConversion(converter);
            entity.Property(e => e.CountryCode).HasMaxLength(10);
            entity.Property(e => e.ContactPhone).HasMaxLength(20).HasConversion(converter);
            entity.Property(e => e.Address).HasMaxLength(512).HasConversion(converter);

            entity.Property(e => e.Metadata).HasColumnType("jsonb");

            entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(256);
            entity.Property(e => e.LastModified).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedBy).HasMaxLength(256);

            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasIndex(e => e.TenantCode, "IX_Tenant_TenantCode").IsUnique();
            entity.HasIndex(e => e.ContactEmail, "IX_Tenant_ContactEmail").IsUnique();

            entity.HasMany(d => d.TenantUsers)
                .WithOne(p => p.Tenant)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tenant_TenantUser");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Role");
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.Code).HasMaxLength(256);
            entity.Property(e => e.Description).HasMaxLength(256);
            entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

            entity.HasMany(d => d.TenantUsers)
                .WithOne(p => p.Role)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TenantUser_Role");

            entity.HasMany(d => d.TenantUserPermissions)
                .WithOne(p => p.Role)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TenantUserPermission_Role");

            entity.HasMany(d => d.RolePermissions)
                .WithOne(p => p.Role)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolePermission_Role");

        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("Permission");
            entity.Property(e => e.Code).HasMaxLength(256);
            entity.Property(e => e.Description).HasMaxLength(256);

            entity.HasMany(d => d.RolePermissions)
            .WithOne(p => p.Permission)
            .HasForeignKey(d => d.PermissionId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_RolePermission_Permission");

            entity.HasMany(d => d.TenantUserPermissions)
            .WithOne(p => p.Permission)
            .HasForeignKey(d => d.PermissionId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_TenantUserPeremissions_Permission");
        });

        modelBuilder.Entity<Resource>(entity =>
        {
            entity.ToTable("Resource");

            entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Code).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(512);
            entity.Property(e => e.DefaultValue).HasMaxLength(256);
            entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

            entity.HasMany<TenantResources>()
                .WithOne()
                .HasForeignKey(tr => tr.ResourceId) 
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TenantResources_Resource");
        });

        modelBuilder.Entity<TenantResources>(entity =>
        {
            entity.ToTable("TenantResources");

            entity.HasKey(tr => tr.Id); 

            entity.Property(tr => tr.Value).HasMaxLength(512);

            // Relación con Tenant
            entity.HasOne<Tenant>()
                .WithMany(t => t.TenantResources) 
                .HasForeignKey(tr => tr.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TenantResources_Tenant");

            // Relación con Resource
            entity.HasOne<Resource>()
                .WithMany(r => r.TenantResources)
                .HasForeignKey(tr => tr.ResourceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TenantResources_Resource");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
