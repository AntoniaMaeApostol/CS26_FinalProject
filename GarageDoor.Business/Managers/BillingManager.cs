using GarageDoor.Business.Interfaces;
using GarageDoor.Business.Security;
using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Managers
{
    public class BillingManager
    {
        private readonly IJobRepository _repo;
        private readonly Authorizer _auth;

        public BillingManager(IJobRepository repo, Authorizer auth)
        {
            _repo = Guard.NotNull(repo, nameof(repo));
            _auth = Guard.NotNull(auth, nameof(auth));
        }

        public JobBilling GetBilling(int actingUserId, int jobId)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            return _repo.GetRequired(jobId).Billing;
        }

        public void UpdateBilling(int actingUserId, int jobId, decimal laborCost, decimal partsCost, decimal additionalCharges)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            job.UpdateBilling(laborCost, partsCost, additionalCharges, actor);
            _repo.Update(job);
        }

        public Invoice GenerateInvoice(int actingUserId, int jobId, DateTime dueDate)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            string invoiceNumber = $"INV-{DateTime.Today:yyyyMMdd}-{job.JobId:D5}";

            Invoice invoice = job.GenerateInvoice(invoiceNumber, dueDate, actor);
            _repo.Update(job);
            return invoice;
        }

        public Invoice GetInvoice(int actingUserId, int jobId)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            return _repo.GetRequired(jobId).Invoice
                   ?? throw new InvalidOperationException("This job has no invoice yet.");
        }

        public void UpdateInvoice(int actingUserId, int jobId, DateTime dueDate)
        {
            Invoice invoice = GetInvoice(actingUserId, jobId);
            invoice.UpdateInvoice(dueDate);
            _repo.Update(invoice.Job);
        }

        public void UpdateInvoiceStatus(int actingUserId, int jobId, InvoiceStatus status)
        {
            Invoice invoice = GetInvoice(actingUserId, jobId);
            invoice.UpdateInvoiceStatus(status);
            _repo.Update(invoice.Job);
        }

        public string PrintInvoice(int actingUserId, int jobId) => GetInvoice(actingUserId, jobId).PrintInvoice();

        public PaymentRecord RecordPayment(int actingUserId, int jobId, decimal amount, PaymentMethod method,
                                           string referenceNumber = "", string notes = "")
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            PaymentRecord payment = job.RecordPayment(amount, method, referenceNumber, notes, actor);
            _repo.Update(job);
            return payment;
        }

        public void ConfirmPayment(int actingUserId, int jobId, int paymentId)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            job.ConfirmPayment(FindPayment(job, paymentId), actor);
            _repo.Update(job);
        }

        public void UpdatePaymentRecord(int actingUserId, int jobId, int paymentId, string referenceNumber, string notes)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            FindPayment(job, paymentId).UpdatePaymentRecord(referenceNumber, notes);
            _repo.Update(job);
        }

        public IReadOnlyList<PaymentRecord> GetPayments(int actingUserId, int jobId)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            return _repo.GetRequired(jobId).PaymentRecords;
        }

        private static PaymentRecord FindPayment(Job job, int paymentId) =>
            job.PaymentRecords.FirstOrDefault(p => p.PaymentId == paymentId)
            ?? throw new KeyNotFoundException($"Payment {paymentId} was not found on this job.");
    }
}
