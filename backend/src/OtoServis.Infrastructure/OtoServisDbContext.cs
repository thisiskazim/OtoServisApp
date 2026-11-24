using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using OtoServis.Domain.Entities;

namespace OtoServis.Infrastructure
{
    public class OtoServisDbContext: DbContext
    {
        public OtoServisDbContext(DbContextOptions<OtoServisDbContext> options)
       : base(options)
        {
        }

        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<User> Users => Set<User>();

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


            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.NormalizedEmail).IsUnique();
            });

        }

    }
}
