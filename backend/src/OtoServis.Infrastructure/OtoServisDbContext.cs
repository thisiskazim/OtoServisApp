using Microsoft.EntityFrameworkCore;
using OtoServis.Application.Auth;
using OtoServis.Domain.Entities;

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
        public DbSet<Customer> Customers => Set<Customer>();

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            EnsureCustomerOwnership();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            EnsureCustomerOwnership();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void EnsureCustomerOwnership()
        {
            foreach (var entry in ChangeTracker.Entries<Customer>())
            {
                if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                {
                    var owner = entry.Property(customer => customer.TenantId);
                    if (owner.CurrentValue != CurrentTenantId || owner.IsModified)
                        throw new InvalidOperationException("Müşteri yalnızca kendi servisi tarafından değiştirilebilir.");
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

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.NormalizedEmail).IsUnique();
            });

        }

    }
}
