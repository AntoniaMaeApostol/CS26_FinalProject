using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class JobAudit
    {
        public int AuditId { get; set; }
        public User CreatedBy { get;  set; } = null!;
        public DateTime CreatedAt { get;  set; } = DateTime.Now;
        public User LastUpdatedBy { get;  set; } = null!;
        public DateTime LastUpdatedAt { get;  set; } = DateTime.Now;

        public JobAudit() { }

        public JobAudit(User createdBy)
        {
            CreatedBy = Guard.NotNull(createdBy, nameof(createdBy));
            LastUpdatedBy = createdBy;
        }

        public void SetLastUpdatedBy(User user)
        {
            LastUpdatedBy = Guard.NotNull(user, nameof(user));
            LastUpdatedAt = DateTime.Now;
        }

        public string GetAuditDetails() =>
            $"Created {CreatedAt:g} by {CreatedBy.FullName} | Updated {LastUpdatedAt:g} by {LastUpdatedBy.FullName}";
    }
}
