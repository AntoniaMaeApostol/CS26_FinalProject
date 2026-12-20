using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public Job Job { get;  set; } = null!;
        public string InvoiceNumber { get;  set; } = string.Empty;
        public DateTime InvoiceDate { get;  set; } = DateTime.Today;
        public DateTime DueDate { get;  set; }
        public InvoiceStatus InvoiceStatus { get;  set; } = InvoiceStatus.Draft;

        public IReadOnlyList<PaymentRecord> PaymentRecords => Job.PaymentRecords;

        public Invoice() { }

        public Invoice(Job job, string invoiceNumber, DateTime dueDate)
        {
            Job = Guard.NotNull(job, nameof(job));
            InvoiceNumber = Guard.NotEmpty(invoiceNumber, nameof(invoiceNumber));
            SetDueDate(dueDate);
        }

        public void UpdateInvoice(DateTime dueDate)
        {
            if (InvoiceStatus == InvoiceStatus.Void || InvoiceStatus == InvoiceStatus.Paid)
                throw new InvalidOperationException($"A {InvoiceStatus} invoice cannot be edited.");
            SetDueDate(dueDate);
        }

        public void UpdateInvoiceStatus(InvoiceStatus status)
        {
            if (InvoiceStatus == InvoiceStatus.Void)
                throw new InvalidOperationException("A void invoice cannot change status.");
            if (status == InvoiceStatus.Paid && Job.Billing.Balance > 0)
                throw new InvalidOperationException("The invoice still has an unpaid balance.");
            InvoiceStatus = status;
        }

        public bool IsOverdue() =>
            InvoiceStatus != InvoiceStatus.Paid && InvoiceStatus != InvoiceStatus.Void &&
            DueDate.Date < DateTime.Today && Job.Billing.Balance > 0;

        public string ViewInvoice() =>
            $"{InvoiceNumber} | {InvoiceStatus} | Due {DueDate:d} | {Job.Billing.GetPaymentSummary()}";

        public string PrintInvoice()
        {
            var b = Job.Billing;
            return string.Join(Environment.NewLine, new[]
            {
            $"INVOICE {InvoiceNumber}",
            $"Date: {InvoiceDate:d}    Due: {DueDate:d}",
            $"Customer: {Job.Customer.CustomerName}",
            $"Labor:              {b.LaborCost:N2}",
            $"Parts:              {b.PartsCost:N2}",
            $"Additional charges: {b.AdditionalCharges:N2}",
            $"Total:              {b.TotalAmount:N2}",
            $"Paid:               {b.TotalPaid:N2}",
            $"Balance:            {b.Balance:N2}",
            $"Status: {InvoiceStatus}"
        });
        }

        // called by Job whenever billing or payments change
        internal void SyncWithBilling()
        {
            if (InvoiceStatus == InvoiceStatus.Void) return;
            var billing = Job.Billing;

            if (billing.TotalAmount > 0 && billing.Balance == 0) InvoiceStatus = InvoiceStatus.Paid;
            else if (billing.TotalPaid > 0) InvoiceStatus = InvoiceStatus.PartiallyPaid;
            else if (InvoiceStatus == InvoiceStatus.Paid || InvoiceStatus == InvoiceStatus.PartiallyPaid)
                InvoiceStatus = InvoiceStatus.Sent;
        }

        private void SetDueDate(DateTime dueDate)
        {
            if (dueDate.Date < InvoiceDate.Date)
                throw new ArgumentException("The due date cannot be before the invoice date.", nameof(dueDate));
            DueDate = dueDate.Date;
        }
    }
}
