using Microsoft.EntityFrameworkCore;
using OtoServis.Application.Auth;
using OtoServis.Domain.Entities;
using OtoServis.Infrastructure.Vehicles;

namespace OtoServis.Infrastructure
{
    public class OtoServisDbContext: DbContext
    {
        private readonly ICurrentTenant _currentTenant;
        private Guid? CurrentTenantId => _currentTenant.TenantId;

        public OtoServisDbContext(DbContextOptions<OtoServisDbContext> options, ICurrentTenant currentTenant)
            : base(options)
        {
            _currentTenant = currentTenant;
        }

        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<QrTag> QrTags => Set<QrTag>();
        public DbSet<VehicleQrTag> VehicleQrTags => Set<VehicleQrTag>();
        public DbSet<Customer> Customers => Set<Customer>();

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            EnsureTenantOwnership();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            EnsureTenantOwnership();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void EnsureTenantOwnership()
        {
            foreach (var entry in ChangeTracker.Entries<TenantBaseEntity>().Where(e => e.Entity is Customer or Vehicle))
            {
                if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                {
                    var owner = entry.Property(customer => customer.TenantId);
                    if (owner.CurrentValue != CurrentTenantId || owner.IsModified)
                        throw new InvalidOperationException("Kayıt yalnızca kendi servisi tarafından değiştirilebilir.");
                }
            }
            foreach (var entry in ChangeTracker.Entries<VehicleQrTag>())
            {
                if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                {
                    var tenantId = entry.Property(link => link.TenantId);

                    if (tenantId.CurrentValue != CurrentTenantId || tenantId.IsModified)
                    {
                        throw new InvalidOperationException(
                            "QR bağlantısı yalnızca kendi servisi tarafından değiştirilebilir.");
                    }
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OtoServisDbContext).Assembly);

            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.HasOne<User>()                  // Bir servisin bir kullanıcı hesabı olur.
                      .WithOne()                       // O hesap da tek bir servise bağlıdır.
                      .HasForeignKey<User>(u => u.TenantId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(t => t.Subdomain).IsUnique();
                entity.Property(t => t.WhatsAppSettingsJson).HasColumnType("jsonb");
            });


            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasQueryFilter(customer => customer.TenantId == CurrentTenantId);
                entity.HasOne<Tenant>().WithMany().HasForeignKey(customer => customer.TenantId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.Property(customer => customer.TenantId).IsConcurrencyToken();
                entity.Property(customer => customer.FullName).HasMaxLength(Customer.FullNameMaxLength);
                entity.Property(customer => customer.Phone).HasMaxLength(Customer.PhoneLength);
                entity.HasIndex(customer => new { customer.TenantId, customer.Phone }).IsUnique();
                entity.ToTable(table => table.HasCheckConstraint("CK_Customers_Phone_Format", "\"Phone\" ~ '^0[0-9]{10}$'"));
                entity.Property(customer => customer.SecondaryPhone).HasMaxLength(Customer.SecondaryPhoneMaxLength);
            });

            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.HasQueryFilter(v => v.TenantId == CurrentTenantId);
                entity.Property(v => v.TenantId).IsConcurrencyToken();
                entity.Property(v => v.Vin).HasMaxLength(Vehicle.VinLength).IsConcurrencyToken();
                entity.Property(v => v.PlateNumber).HasMaxLength(Vehicle.PlateNumberMaxLength);
                entity.Property(v => v.Brand).HasMaxLength(Vehicle.BrandMaxLength);
                entity.Property(v => v.Model).HasMaxLength(Vehicle.ModelMaxLength);

                entity.HasOne<Customer>().WithMany()
                    .HasForeignKey(v => new { v.TenantId, v.CustomerId })
                    .HasPrincipalKey(c => new { c.TenantId, c.Id })
                    .HasConstraintName(VehicleRepository.CustomerForeignKey)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(v => new { v.TenantId, v.PlateNumber })
                    .HasDatabaseName(VehicleRepository.PlateIndex).IsUnique();
                entity.HasIndex(v => new { v.TenantId, v.Vin })
                    .HasDatabaseName(VehicleRepository.VinIndex).IsUnique();
            });

            modelBuilder.Entity<VehicleQrTag>(entity =>
            {
                entity.HasKey(link => new { link.QrTagId, link.TenantId });

                entity.HasQueryFilter(link => link.TenantId == CurrentTenantId);

                entity.HasOne<QrTag>()
                    .WithMany()
                    .HasForeignKey(link => link.QrTagId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Vehicle>()
                    .WithMany()
                    .HasForeignKey(link => new { link.TenantId, link.VehicleId })
                    .HasPrincipalKey(vehicle => new { vehicle.TenantId, vehicle.Id })
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.NormalizedEmail).IsUnique();
            });

        }

    }
}
