using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class JobBilling
    {
        public int BillingId { get; set; }
        public decimal LaborCost { get;  set; }
        public decimal PartsCost { get;  set; }
        public decimal AdditionalCharges { get;  set; }
        public decimal TotalPaid { get;  set; }

        public decimal TotalAmount => LaborCost + PartsCost + AdditionalCharges;   // calculated: never out of sync
        public decimal Balance => TotalAmount - TotalPaid;

        public JobBilling() { }

        public decimal CalculateTotal() => TotalAmount;
        public decimal CalculateBalance() => Balance;

        public string GetPaymentSummary() =>
            $"Total: {TotalAmount:N2} | Paid: {TotalPaid:N2} | Balance: {Balance:N2}";

        // technicians should not see money details
        public bool IsBillingVisible(User viewer) => Guard.NotNull(viewer, nameof(viewer)).Role != Role.Technician;

        public void UpdateBillingDetails(decimal laborCost, decimal partsCost, decimal additionalCharges)
        {
            Guard.NotNegative(laborCost, nameof(laborCost));
            Guard.NotNegative(partsCost, nameof(partsCost));
            Guard.NotNegative(additionalCharges, nameof(additionalCharges));
            if (laborCost + partsCost + additionalCharges < TotalPaid)
                throw new InvalidOperationException("The new total cannot be less than what was already paid.");

            LaborCost = laborCost;
            PartsCost = partsCost;
            AdditionalCharges = additionalCharges;
        }

        public void ApplyPayment(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Payment must be greater than zero.", nameof(amount));
            if (amount > Balance) throw new InvalidOperationException("Payment exceeds the remaining balance.");
            TotalPaid += amount;
        }
    }
}
