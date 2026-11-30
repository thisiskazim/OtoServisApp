using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Domain.Entities
{
    public abstract class TenantBaseEntity:BaseEntity
    {
        public Guid TenantId { get; private set; }

        // EF Core'un nesneyi veritabanından oluşturabilmesi için.
        protected TenantBaseEntity()
        {
        }

        protected TenantBaseEntity(Guid tenantId)
        {
            if (tenantId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Kayıt bir servise bağlı olmalıdır.",
                    nameof(tenantId));
            }

            TenantId = tenantId;
        }
    }
}
