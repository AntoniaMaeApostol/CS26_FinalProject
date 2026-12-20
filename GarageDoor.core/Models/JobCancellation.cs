using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class JobCancellation
    {
        public int CancellationId { get; set; }
        public DateTime CancellationDate { get;  set; } = DateTime.Now;
        public string CancellationReason { get;  set; } = string.Empty;
        public User CancelledBy { get;  set; } = null!;

        public JobCancellation() { }

        public JobCancellation(string reason, User cancelledBy)
        {
            CancellationReason = Guard.NotEmpty(reason, nameof(reason));
            CancelledBy = Guard.NotNull(cancelledBy, nameof(cancelledBy));
        }

        public string GetCancellationDetails() =>
            $"{CancellationDate:g} | By {CancelledBy.FullName} | {CancellationReason}";
    
}
}
