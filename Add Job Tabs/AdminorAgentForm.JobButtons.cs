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
        private void btnClearAppt_Click(object sender, EventArgs e)
        {
            var job = _job;
            var current = job?.Appointments.LastOrDefault(x => !x.IsCancelled);
            if (job != null && current != null)
            {
                if (MessageBox.Show("Cancel the scheduled appointment?", "Appointment", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                if (!UiHelper.Try(() => AppServices.Appointments.CancelAppointment(AppServices.Me, job.JobId, current.AppointmentId))) return;
            }
            comboStartTime.SelectedIndex = comboEndTime.SelectedIndex = -1;
            RefreshTechnicians();
        }

        private void btnRecPayment_Click(object sender, EventArgs e)
        {
            var job = _job;
            if (job is null) { MessageBox.Show("Save the job first."); return; }
            if (comboPayMethod.SelectedItem is not PaymentMethod method) { MessageBox.Show("Choose a payment method."); return; }

            if (!PromptPayment(method, job.Billing.Balance, out decimal amount, out string reference)) return;
            if (amount <= 0 || amount > job.Billing.Balance)
            {
                MessageBox.Show($"The amount must be more than 0 and at most the balance ({job.Billing.Balance:N2}).");
                return;
            }
            if (method != PaymentMethod.Cash && reference.Length == 0)
            {
                MessageBox.Show("Enter the reference number for this payment method.");
                return;
            }

            if (UiHelper.Try(() =>
            {
                var payment = AppServices.Billing.RecordPayment(AppServices.Me, job.JobId, amount, method, reference);
                AppServices.Billing.ConfirmPayment(AppServices.Me, job.JobId, payment.PaymentId);
            }))
                ShowJob(job);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            var job = _job;
            if (job is null) { MessageBox.Show("Save the job first."); return; }
            if (job.Billing.Balance > 0 &&
                MessageBox.Show($"There is still a balance of {job.Billing.Balance:N2}. Close the job anyway?",
                                "Close job", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            if (UiHelper.Try(() => ChangeStatus(job, JobStatus.Closed))) ShowJob(job);
        }


        private void btnSaveJob_Click(object sender, EventArgs e)
        {
            if (!RequiredFieldsFilled()) return;

            if (!UiHelper.Try(SaveJob))
            {
                // a step failed and a message was shown; if the job itself was already created,
                // pressing the button again updates that job instead of creating a second one
                if (_job != null) btnSaveJob.Text = UpdateJobText;
                return;
            }

            ClearJobForm();                                   // empty form, button back to "Save Job"
            tabMain.SelectedTab = tabMessages;                // the Messages tab refreshes itself when it opens

        }




        private void txtPhone_Leave(object sender, EventArgs e)
        {
            if (_job != null || Blank(txtPhone.Text)) return;
            string phone = txtPhone.Text.Trim();
            UiHelper.Try(() =>
            {
                var c = AppServices.Customers.SearchCustomers(AppServices.Me, phone).FirstOrDefault(x => x.PhoneNumber == phone);
                if (c is null) return;
                txtName.Text = c.CustomerName;
                txtPhone2.Text = c.Phone2;
                txtEmail.Text = c.Email;
                comboCountry.Text = c.Country;
                comboState.Text = c.State;
                txtAddress.Text = c.Address;
                txtCity.Text = c.City;
                txtZip.Text = c.ZipCode;
            });
        }

      
        

    }
}
