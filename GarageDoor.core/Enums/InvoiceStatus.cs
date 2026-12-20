using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Enums
{
    public enum InvoiceStatus
    {
        Draft, Sent, PartiallyPaid, Paid, Overdue, Void
    }
}
