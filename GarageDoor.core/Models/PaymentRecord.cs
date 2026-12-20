using GarageDoor.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class PaymentRecord
    {
        public int PaymentId { get; set; }
        public DateTime PaymentDate { get;  set; } = DateTime.Now;
        public decimal AmountPaid { get;  set; }
        public PaymentMethod PaymentMethod { get;  set; }
        public PaymentStatus PaymentStatus { get;  set; } = PaymentStatus.Pending;
        public string ReferenceNumber { get;  set; } = string.Empty;
        public string PaymentNotes { get;  set; } = string.Empty;

        public PaymentRecord() { }

        public PaymentRecord(decimal amount, PaymentMethod method, string referenceNumber, string notes)
        {
            if (amount <= 0) throw new ArgumentException("Payment must be greater than zero.", nameof(amount));
            AmountPaid = amount;
            PaymentMethod = method;
            ReferenceNumber = (referenceNumber ?? string.Empty).Trim();
            PaymentNotes = (notes ?? string.Empty).Trim();
        }
        public void UpdatePaymentRecord(string referenceNumber, string notes)
        {
            if (PaymentStatus != PaymentStatus.Pending)
                throw new InvalidOperationException("Only pending payments can be edited.");
            ReferenceNumber = (referenceNumber ?? string.Empty).Trim();
            PaymentNotes = (notes ?? string.Empty).Trim();
        }

        // cash needs no reference; every other method must have one
        public bool VerifyPayment() =>
            AmountPaid > 0 && (PaymentMethod == PaymentMethod.Cash || ReferenceNumber.Length > 0);

        public string GetPaymentDetails() =>
            $"{PaymentDate:g} | {AmountPaid:N2} | {PaymentMethod} | {PaymentStatus} | Ref: {ReferenceNumber}";

        internal void MarkCompleted() => PaymentStatus = PaymentStatus.Completed;
    }
}
