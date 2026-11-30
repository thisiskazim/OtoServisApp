using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; private set; }
        public bool IsActive { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset? UpdatedAt { get; private set; }

        protected BaseEntity()
        {
            Id = Guid.NewGuid();
            IsActive = true;
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public void Activate()
        {
            if (IsActive)
                return;

            IsActive = true;
            MarkUpdated();
        }

        public void Deactivate()
        {
            if (!IsActive)
                return;

            IsActive = false;
            MarkUpdated();
        }

        protected void MarkUpdated()
        {
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
