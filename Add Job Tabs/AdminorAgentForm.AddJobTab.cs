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
        private const string SaveJobText = "Save Job";
        private const string UpdateJobText = "Update Job";

        private Job? _job;           // null = a new job is being entered; otherwise the job being edited
        private bool _loading;       // true while code fills the form, so events don't fire

        private static readonly JobStatus[] StatusFlow =
            { JobStatus.Pending, JobStatus.Scheduled, JobStatus.Scheduled, JobStatus.InProgress, JobStatus.Closed };

        // ============ SET UP (called once from the Load event) ============
        private void InitJobTab()
        {
            comboJobDesc.DataSource = Enum.GetValues<JobDescription>();
            comboAdSource.DataSource = Enum.GetValues<AdSource>();
            comboStatus.DataSource = Enum.GetValues<JobStatus>();
            comboPayMethod.DataSource = Enum.GetValues<PaymentMethod>();
            foreach (var box in new ComboBox[] { comboJobDesc, comboAdSource, comboStatus, comboPayMethod, comboStartTime, comboEndTime })
                box.DropDownStyle = ComboBoxStyle.DropDownList;

            // appointment times: 6:00 AM to 8:00 PM in 30-minute steps
            var times = Enumerable.Range(12, 29)
                .Select(i => DateTime.Today.AddMinutes(i * 30).ToString("t")).ToArray();
            comboStartTime.Items.AddRange(times);
            comboEndTime.Items.AddRange(times);

            foreach (var box in new TextBox[] { txtTotal, txtTotalPaid, txtBalance }) box.ReadOnly = true;
            comboWho.Enabled = false;
            lstLog.HorizontalScrollbar = true;

            dateTimeAppt.ValueChanged += (s, e) => { if (!_loading) RefreshTechnicians(); };
            comboStartTime.SelectedIndexChanged += (s, e) => { if (!_loading) RefreshTechnicians(); };
            comboEndTime.SelectedIndexChanged += (s, e) => { if (!_loading) RefreshTechnicians(); };
            foreach (var box in new TextBox[] { textBoxPaymentBilling, txtPartCost, txtAddCharge })
                box.TextChanged += (s, e) => { if (!_loading) ShowTotals(); };

            comboStatus.SelectedIndexChanged += (s, e) =>
            {
                if (_loading || _job?.Cancellation != null) return;
                comboWho.Items.Clear();                              // "Who canceled?" = whoever is signed in
                if (comboStatus.SelectedItem is JobStatus.Cancelled)
                {
                    comboWho.Items.Add(AppServices.CurrentUser!.FullName);
                    comboWho.SelectedIndex = 0;
                }
            };

            btnSaveJob.Click += btnSaveJob_Click;
            btnRecPayment.Click += btnRecPayment_Click;
            btnClose.Click += btnClose_Click;
            btnClearAppt.Click += btnClearAppt_Click;
            txtPhone.Leave += txtPhone_Leave;

            ClearJobForm();
        }

        // ============ NEW JOB / OPEN AN EXISTING JOB ============
        private void ClearJobForm()
        {
            _loading = true;
            _job = null;
            foreach (var box in new TextBox[] { txtCompany, txtName, txtPhone, txtPhone2, txtEmail, txtAddress, txtCity,
                                                txtZip, txtNotes, textBoxPaymentBilling, txtPartCost, txtAddCharge, txtReasonCancel })
                box.Clear();
            comboCountry.SelectedIndex = comboState.SelectedIndex = -1;
            comboJobDesc.SelectedIndex = comboAdSource.SelectedIndex = comboPayMethod.SelectedIndex = -1;
            comboStartTime.SelectedIndex = comboEndTime.SelectedIndex = -1;
            comboWho.Items.Clear();
            comboStatus.SelectedItem = JobStatus.Pending;
            dateTimeJobCreated.Value = dateTimeAppt.Value = DateTime.Today;
            chkSMS.Checked = true;
            chkEmail.Checked = false;
            btnSaveJob.Text = SaveJobText;                    // back to "Save Job"
            _loading = false;

            ShowLog(null);
            ShowTotals();
            RefreshTechnicians();
        }

        // fills the form with a saved job (used by the Edit Job buttons on the Messages tab)
        private void ShowJob(Job job)
        {
            _loading = true;
            _job = job;
            var c = job.Customer;

            txtCompany.Text = job.CompanyName;
            txtName.Text = c.CustomerName;
            txtPhone.Text = c.PhoneNumber;
            txtPhone2.Text = c.Phone2;
            txtEmail.Text = c.Email;
            comboCountry.Text = c.Country;
            comboState.Text = c.State;
            txtAddress.Text = c.Address;
            txtCity.Text = c.City;
            txtZip.Text = c.ZipCode;
            txtNotes.Text = job.JobNotes;

            dateTimeJobCreated.Value = job.JobDate;
            comboStatus.SelectedItem = job.JobStatus;
            comboJobDesc.SelectedItem = job.JobDescription;
            comboAdSource.SelectedItem = job.AdSource;

            var pref = AppServices.Notifications.GetPreference(AppServices.Me, job.JobId);
            chkSMS.Checked = pref.SmsEnabled;
            chkEmail.Checked = pref.EmailEnabled;

            var appt = job.Appointments.LastOrDefault(x => !x.IsCancelled);
            if (appt is null) comboStartTime.SelectedIndex = comboEndTime.SelectedIndex = -1;
            else
            {
                dateTimeAppt.Value = appt.AppointmentDate;
                comboStartTime.Text = DateTime.Today.Add(appt.StartTime).ToString("t");
                comboEndTime.Text = DateTime.Today.Add(appt.EndTime).ToString("t");
            }

            comboWho.Items.Clear();
            if (job.Cancellation is { } cancel)
            {
                comboWho.Items.Add(cancel.CancelledBy.FullName);
                comboWho.SelectedIndex = 0;
                comboWho.Text = cancel.CancellationReason;
            }
            else txtReasonCancel.Clear();

            textBoxPaymentBilling.Text = job.Billing.LaborCost.ToString("0.00");
            txtPartCost.Text = job.Billing.PartsCost.ToString("0.00");
            txtAddCharge.Text = job.Billing.AdditionalCharges.ToString("0.00");

            btnSaveJob.Text = UpdateJobText;                  // editing: the button says "Update Job"
            _loading = false;

            ShowLog(job);
            ShowTotals();
            RefreshTechnicians(job.AssignedTech);
        }

        // Log tab: who created and last updated the job, then every change (newest first) with previous and new values
        private void ShowLog(Job? job)
        {
            lstLog.BeginUpdate();
            lstLog.Items.Clear();

            if (job is null)
                lstLog.Items.Add("Save the job to start its activity log.");
            else
            {
                lstLog.Items.Add($"Created by:         {job.Audit.CreatedBy.FullName}   on {job.Audit.CreatedAt:f}");
                lstLog.Items.Add($"Last updated by:  {job.Audit.LastUpdatedBy.FullName}   on {job.Audit.LastUpdatedAt:f}");
                lstLog.Items.Add("");
                lstLog.Items.Add("HISTORY (newest first)");

                foreach (var entry in AppServices.Jobs.GetActivityHistory(AppServices.Me, job.JobId).Reverse())
                {
                    lstLog.Items.Add($"{entry.ActionDateTime:g}   |   {entry.PerformedBy.FullName}   |   {entry.ActionDescription}");
                    if (entry.PreviousValue.Length > 0 || entry.NewValue.Length > 0)
                        lstLog.Items.Add($"          Previous: {LogValue(entry.PreviousValue)}      New: {LogValue(entry.NewValue)}");
                }
            }

            lstLog.EndUpdate();
        }

        private static string LogValue(string value) =>
            string.IsNullOrWhiteSpace(value) ? "(none)" : value.Replace("\r", " ").Replace("\n", " ");


    }
    }
