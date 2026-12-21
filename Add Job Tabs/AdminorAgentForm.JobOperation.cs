using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Garage_Door_Services 
{
    public partial class AdminorAgentForm
    {
        private void SaveJob()
        {
            int me = AppServices.Me;
            var description = (JobDescription)comboJobDesc.SelectedItem!;
            var adSource = comboAdSource.SelectedItem is AdSource src ? src : AdSource.Other;
            var targetStatus = (JobStatus)comboStatus.SelectedItem!;
            bool closed = _job != null && (_job.JobStatus == JobStatus.Closed || _job.JobStatus == JobStatus.Cancelled);

            string phone = txtPhone.Text.Trim();
            string name = new[] { txtName.Text, txtCompany.Text, phone }.First(s => !string.IsNullOrWhiteSpace(s)).Trim();

            // 1) customer + job
            bool isNew = _job is null;
            Job job;
            if (isNew)
            {
                Customer customer = FindOrSaveCustomer(me, name, phone);
                job = AppServices.Jobs.CreateJob(me, customer.CustomerId, description, adSource, txtCompany.Text, txtNotes.Text);
                _job = job;      // kept right away: if a later step fails, saving again edits this job instead of duplicating it
            }
            else
            {
                job = _job!;     // same job id, same creation date: only the changed values are written
                AppServices.Jobs.UpdateJobCustomer(me, job.JobId, name, phone, txtAddress.Text, txtCity.Text,
                    comboState.Text, txtZip.Text, comboCountry.Text, txtEmail.Text, txtPhone2.Text);
            }
            JobStatus statusBefore = job.JobStatus;              // before the appointment can move it to Scheduled

            // 2) job details (an existing job always goes through UpdateJob; a new one only if the job date differs from today)
            if (!closed && (!isNew || dateTimeJobCreated.Value.Date != job.JobDate))
                AppServices.Jobs.UpdateJob(me, job.JobId, txtCompany.Text, dateTimeJobCreated.Value.Date,
                                           description, adSource, txtNotes.Text);

            // 3) SMS / e-mail choice
            AppServices.Notifications.UpdatePreference(me, job.JobId, chkSMS.Checked, chkEmail.Checked);

            if (!closed)
            {
                // 4) appointment
                if (TryGetAppointment(out var start, out var end))
                {
                    DateTime date = dateTimeAppt.Value.Date;
                    var current = job.Appointments.LastOrDefault(x => !x.IsCancelled);
                    if (current is null)
                        AppServices.Appointments.ScheduleAppointment(me, job.JobId, date, start, end);
                    else if (current.AppointmentDate != date || current.StartTime != start || current.EndTime != end)
                        AppServices.Appointments.RescheduleAppointment(me, job.JobId, current.AppointmentId, date, start, end);
                }

                // 5) technician
                if (comboTech.SelectedItem is Technician tech && tech != job.AssignedTech)
                {
                    if (job.AssignedTech is null) AppServices.Jobs.AssignTech(me, job.JobId, tech.UserId);
                    else AppServices.Jobs.ChangeTech(me, job.JobId, tech.UserId);
                }
            }

            // 6) billing
            if (job.JobStatus != JobStatus.Cancelled)
            {
                decimal labor = Money(textBoxPaymentBilling, "Payment Billing"), parts = Money(txtPartCost, "Part Cost"),
                        extra = Money(txtAddCharge, "Additional Charge");
                var b = job.Billing;
                if (labor != b.LaborCost || parts != b.PartsCost || extra != b.AdditionalCharges)
                    AppServices.Billing.UpdateBilling(me, job.JobId, labor, parts, extra);
            }

            // 7) status (only when the user changed it)
            if (targetStatus != statusBefore) ChangeStatus(job, targetStatus);
        }

        // a new job uses the customer with the same phone number (and updates their details), or creates a new customer
        private Customer FindOrSaveCustomer(int me, string name, string phone)
        {
            var existing = AppServices.Customers.SearchCustomers(me, phone).FirstOrDefault(c => c.PhoneNumber == phone);
            if (existing is null)
                return AppServices.Customers.AddCustomer(me, name, phone, txtAddress.Text, txtCity.Text,
                    comboState.Text, txtZip.Text, comboCountry.Text, txtEmail.Text, txtPhone2.Text);

            AppServices.Customers.UpdateCustomer(me, existing.CustomerId, name, phone, txtAddress.Text, txtCity.Text,
                comboState.Text, txtZip.Text, comboCountry.Text, txtEmail.Text, txtPhone2.Text, existing.CrossStreet);
            return existing;
        }

        // moves a job to the chosen status; forward moves pass through each step the rules require
        private void ChangeStatus(Job job, JobStatus target)
        {
            int me = AppServices.Me;
            if (job.JobStatus == target) return;

            if (target == JobStatus.Cancelled)
            {
                AppServices.Jobs.CancelJob(me, job.JobId, txtReasonCancel.Text);
                return;
            }

            int from = Array.IndexOf(StatusFlow, job.JobStatus), to = Array.IndexOf(StatusFlow, target);
            if (to > from)
                for (int i = from + 1; i <= to; i++)
                    AppServices.Jobs.UpdateJobStatus(me, job.JobId, StatusFlow[i]);    // e.g. "assign a technician before dispatching"
            else
                AppServices.Jobs.UpdateJobStatus(me, job.JobId, target);
        }

    }
}
