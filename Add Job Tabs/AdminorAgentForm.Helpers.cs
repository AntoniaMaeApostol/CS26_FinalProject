using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Text;

namespace Garage_Door_Services 
{
    public partial class AdminorAgentForm
    {
        private void RefreshTechnicians(Technician? select = null)
        {
            int? keepId = select?.UserId ?? (comboTech.SelectedItem as Technician)?.UserId;

            // with an appointment time chosen, list only the technicians who are free then
            IEnumerable<Technician> techs = TryGetAppointment(out var start, out var end)
                ? AppServices.Technicians.GetAvailableTechnicians(AppServices.Me, dateTimeAppt.Value.Date, start, end)
                : AppServices.Users.GetTechnicians();

            var list = techs.ToList();
            if (_job?.AssignedTech is { } assigned && !list.Contains(assigned)) list.Add(assigned);

            comboTech.DisplayMember = nameof(Technician.FullName);
            comboTech.ValueMember = nameof(Technician.UserId);
            comboTech.DataSource = list;
            comboTech.SelectedItem = list.FirstOrDefault(t => t.UserId == keepId);    // null = nothing selected
        }

        private bool TryGetAppointment(out TimeSpan start, out TimeSpan end)
        {
            start = end = TimeSpan.Zero;
            if (string.IsNullOrWhiteSpace(comboStartTime.Text) || string.IsNullOrWhiteSpace(comboEndTime.Text)) return false;
            start = DateTime.Parse(comboStartTime.Text).TimeOfDay;
            end = DateTime.Parse(comboEndTime.Text).TimeOfDay;
            return true;
        }

        private void ShowTotals()
        {
            decimal total = SafeMoney(textBoxPaymentBilling) + SafeMoney(txtPartCost) + SafeMoney(txtAddCharge);
            decimal paid = _job?.Billing.TotalPaid ?? 0m;
            txtTotal.Text = total.ToString("N2");
            txtTotalPaid.Text = paid.ToString("N2");
            txtBalance.Text = (total - paid).ToString("N2");
        }

        private static decimal Money(TextBox box, string field)
        {
            if (string.IsNullOrWhiteSpace(box.Text)) return 0m;
            if (!decimal.TryParse(box.Text, out var value) || value < 0)
                throw new ArgumentException($"Enter a valid amount for {field}.");
            return value;
        }

        private static decimal SafeMoney(TextBox box) => decimal.TryParse(box.Text, out var v) && v >= 0 ? v : 0m;

        // empty, or still showing a "Select ..." placeholder
        private static bool Blank(string s) =>
            string.IsNullOrWhiteSpace(s) || s.StartsWith("Select ", StringComparison.OrdinalIgnoreCase);

        private bool RequiredFieldsFilled()
        {
            var missing = new List<string>();
            if (Blank(txtPhone.Text)) missing.Add("Phone");
            if (Blank(comboCountry.Text)) missing.Add("Country");
            if (Blank(comboState.Text)) missing.Add("State / Province");
            if (Blank(txtAddress.Text)) missing.Add("Address");
            if (Blank(txtCity.Text)) missing.Add("City");
            if (Blank(txtZip.Text)) missing.Add("Zip");
            if (comboJobDesc.SelectedItem is null) missing.Add("Job Description");
            if (comboStatus.SelectedItem is null) missing.Add("Status");
            if (comboTech.SelectedItem is null) missing.Add("Technician");
            if (comboStatus.SelectedItem is JobStatus.Cancelled && Blank(txtReasonCancel.Text)) missing.Add("Why? (cancel reason)");

            if (missing.Count == 0) return true;
            MessageBox.Show("Please fill in: " + string.Join(", ", missing), "Missing information");
            return false;
        }

        // a small popup asking for the payment amount and reference number
        private static bool PromptPayment(PaymentMethod method, decimal balance, out decimal amount, out string reference)
        {
            using var dlg = new Form
            {
                Text = "Record payment",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(310, 130)
            };
            var numAmount = new NumericUpDown
            {
                Left = 110,
                Top = 12,
                Width = 180,
                DecimalPlaces = 2,
                Maximum = 100000000m,
                Value = Math.Max(0m, Math.Min(balance, 100000000m))
            };
            var txtRef = new TextBox { Left = 110, Top = 47, Width = 180, Enabled = method != PaymentMethod.Cash };
            var ok = new Button { Text = "OK", Left = 130, Top = 90, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Left = 215, Top = 90, DialogResult = DialogResult.Cancel };
            dlg.Controls.AddRange(new Control[]
            {
                new Label { Text = "Amount", Left = 12, Top = 15, AutoSize = true },
                new Label { Text = "Reference no.", Left = 12, Top = 50, AutoSize = true },
                numAmount, txtRef, ok, cancel
            });
            dlg.AcceptButton = ok;
            dlg.CancelButton = cancel;

            bool accepted = dlg.ShowDialog() == DialogResult.OK;
            amount = numAmount.Value;
            reference = txtRef.Text.Trim();
            return accepted;
        }

    }
}
