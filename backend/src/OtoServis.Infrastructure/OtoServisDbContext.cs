using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OtoServis.Application.Auth;
using OtoServis.Domain.Entities;
using OtoServis.Infrastructure.Vehicles;

namespace OtoServis.Infrastructure
{
    public class OtoServisDbContext: DbContext
    {
        internal const string TenantFilterName = "TenantIsolation";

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
            var currentTenantId = CurrentTenantId;

            var changedEntries = ChangeTracker.Entries<TenantBaseEntity>()
                .Where(entry => entry.State is
                    EntityState.Added or EntityState.Modified or EntityState.Deleted);

            foreach (var entry in changedEntries)
            {
                var owner = entry.Property(entity => entity.TenantId);

                if (entry.State == EntityState.Added &&
                    entry.Entity is User &&
                    IsNewTenant(owner.CurrentValue))
                {
                    continue;
                }

                var tenantChanged = entry.State != EntityState.Added &&
                    (owner.IsModified || owner.OriginalValue != owner.CurrentValue);

                if (owner.CurrentValue != currentTenantId || tenantChanged)
                {
                    throw new InvalidOperationException(
                        "Kayıt yalnızca kendi servisi tarafından değiştirilebilir.");
                }
            }
        }

        private bool IsNewTenant(Guid tenantId) =>
            ChangeTracker.Entries<Tenant>().Any(entry =>
                entry.State == EntityState.Added &&
                entry.Entity.Id == tenantId);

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
                entity.HasOne<Tenant>().WithMany().HasForeignKey(customer => customer.TenantId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.Property(customer => customer.FullName).HasMaxLength(Customer.FullNameMaxLength);
                entity.Property(customer => customer.Phone).HasMaxLength(Customer.PhoneLength);
                entity.HasIndex(customer => new { customer.TenantId, customer.Phone }).IsUnique();
                entity.ToTable(table => table.HasCheckConstraint("CK_Customers_Phone_Format", "\"Phone\" ~ '^0[0-9]{10}$'"));
                entity.Property(customer => customer.SecondaryPhone).HasMaxLength(Customer.SecondaryPhoneMaxLength);
            });

            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.Property(v => v.Version).IsConcurrencyToken();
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
                entity.Ignore(link => link.Id);
                entity.HasKey(link => new { link.QrTagId, link.TenantId });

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

            ConfigureTenantIsolation(modelBuilder);
        }

        private void ConfigureTenantIsolation(ModelBuilder modelBuilder)
        {
            const string tenantPropertyName = nameof(TenantBaseEntity.TenantId);
            Expression<Func<Guid?>> sessionTenantId = () => CurrentTenantId;

            foreach (var entityType in modelBuilder.Model.GetEntityTypes().ToArray())
            {
                var tenantProperty = entityType.FindProperty(tenantPropertyName);
                var tenantOwned = typeof(TenantBaseEntity).IsAssignableFrom(entityType.ClrType);

                if (!tenantOwned && tenantProperty is null)
                    continue;

                if (!tenantOwned || tenantProperty is null || tenantProperty.ClrType != typeof(Guid))
                {
                    throw new InvalidOperationException(
                        $"{entityType.ClrType.Name} için tenant sahipliği doğru yapılandırılmamış.");
                }

                if (entityType.BaseType is not null)
                {
                    if (!typeof(TenantBaseEntity).IsAssignableFrom(entityType.BaseType.ClrType))
                    {
                        throw new InvalidOperationException(
                            "Tenant filtresi EF kalıtım hiyerarşisinin kökünde tanımlanmalıdır.");
                    }

                    continue;
                }

                var record = Expression.Parameter(entityType.ClrType, "record");
                var owner = Expression.Property(record, tenantPropertyName);
                var matchesTenant = Expression.Equal(
                    Expression.Convert(owner, typeof(Guid?)),
                    sessionTenantId.Body);

                var entity = modelBuilder.Entity(entityType.ClrType);
                entity.HasQueryFilter(TenantFilterName, Expression.Lambda(matchesTenant, record));

                if (entityType.FindPrimaryKey()?.Properties.Contains(tenantProperty) != true)
                {
                    entity.Property<Guid>(tenantPropertyName).IsConcurrencyToken();
                }
            }
        }
    }
}
