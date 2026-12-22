using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GarageDoor.Data;

namespace Garage_Door_Services
{
    public partial class AdminorAgentForm
    {
        private readonly PaymentsReportRepository paymentsRepo =
            new PaymentsReportRepository(AppServices.Database);
        private readonly DataGridView dgvPayments = new DataGridView();
        private readonly Panel pnlTechRows = new Panel { Dock = DockStyle.Top };
        private int selectedTechId;

        private static readonly DateTime FirstDate = new DateTime(2000, 1, 1);
        private static readonly DateTime LastDate = new DateTime(2100, 1, 1);

        // Call once, right after InitializeComponent()
        private void InitPayments()
        {
            // Hide the sample row and empty yellow bar from the designer
            pnlCardInfo.Visible = false;
            pnlCardsTotal.Visible = false;

            pnlTechCard.Controls.Add(pnlTechRows);
            pnlTechCard.Controls.SetChildIndex(pnlTechRows, pnlTechCard.Controls.GetChildIndex(pnlCardInfo));
            pnlTechCard.Controls.Add(dgvPayments);
            dgvPayments.Dock = DockStyle.Fill;
            dgvPayments.BringToFront();
            SetUpGrid();

            btnSelectAll.Click += (s, e) => CheckAll(true);
            btnDeselectAll.Click += (s, e) => CheckAll(false);
            btnSettleSelected.Click += (s, e) => SetSelected(true);
            btnUnsettleSelected.Click += (s, e) => SetSelected(false);
            btnSettleAll.Click += (s, e) => Settle(JobRows(), true);
            btnUnsettleAll.Click += (s, e) => Settle(JobRows(), false);
            btnEmailAllTech.Click += async (s, e) =>
                await EmailTechnicians(paymentsRepo.GetTechnicians(FirstDate, LastDate));
            btnSearch.Click += (s, e) => ShowTechnicians();
            btnClear.Click += (s, e) => { txtBoxAlltechAndCompHolder.Clear(); ShowTechnicians(); };
            tabMain.SelectedIndexChanged += (s, e) =>
            {
                if (tabMain.SelectedTab == tabReports) ShowTechnicians();
            };

            ShowTechnicians();
        }

        private void SetUpGrid()
        {
            var g = dgvPayments;
            g.AllowUserToAddRows = false;
            g.AllowUserToResizeRows = false;
            g.RowHeadersVisible = false;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(65, 105, 170);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 190);
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            g.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "", FillWeight = 25 });
            string[] headers = { "Invoice", "Job", "Date", "Address", "%", "Total", "Parts",
                "Co. Parts", "Cash", "Credit", "Check", "Fees", "+ Fees", "Profit", "Balance" };
            foreach (var h in headers)
                g.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = h,
                    HeaderText = h,
                    ReadOnly = true,
                    FillWeight = h == "Address" ? 220 : 75,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });

            g.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (g.IsCurrentCellDirty) g.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            g.CellValueChanged += (s, e) => UpdateButtons();
        }

        private void ShowTechnicians()
        {
            var techs = paymentsRepo.GetTechnicians(FirstDate, LastDate, txtBoxAlltechAndCompHolder.Text);
            lblTechnicianHolder.Text = $"Technicians ({techs.Count})";

            pnlTechRows.Controls.Clear();
            foreach (var t in techs)
            {
                var row = new Panel { Dock = DockStyle.Top, Height = 60, Cursor = Cursors.Hand };
                var bold = new Font("Segoe UI", 11F, FontStyle.Bold);
                row.Controls.Add(new Label { Text = t.Name, AutoSize = true, Font = bold, Location = new Point(24, 14) });
                row.Controls.Add(new Label { Text = t.Phone, AutoSize = true, ForeColor = Color.Gray, Location = new Point(24, 34) });
                row.Controls.Add(new Label { Text = t.Jobs.ToString(), AutoSize = true, Font = bold, Location = new Point(648, 21) });

                int id = t.TechnicianId;
                row.Click += (s, e) => LoadPaymentJobs(id);
                foreach (Control c in row.Controls) c.Click += (s, e) => LoadPaymentJobs(id);

                // Added after the click loop, so it does not also open the jobs
                var email = new LinkLabel { Text = "Email", AutoSize = true, Font = bold, Location = new Point(902, 22) };
                var tech = t;
                email.LinkClicked += async (s, e) => await EmailTechnicians(new List<TechnicianSummary> { tech });
                row.Controls.Add(email);

                pnlTechRows.Controls.Add(row);
                row.BringToFront();
            }
            pnlTechRows.Height = techs.Count * 60;

            var first = techs.FirstOrDefault(t => t.TechnicianId == selectedTechId && t.Jobs > 0)
                        ?? techs.FirstOrDefault(t => t.Jobs > 0);
            LoadPaymentJobs(first?.TechnicianId ?? 0);
        }

        private static string Money(decimal v) => "$" + v.ToString("0.00");

        private void LoadPaymentJobs(int technicianId)
        {
            selectedTechId = technicianId;
            var jobs = paymentsRepo.GetJobs(technicianId, FirstDate, LastDate);
            var g = dgvPayments;
            g.Rows.Clear();

            foreach (var j in jobs)
            {
                var comma = j.Address.IndexOf(',');
                var address = comma < 0 ? j.Address
                    : j.Address.Substring(0, comma) + "\n" + j.Address.Substring(comma + 1).Trim();
                int i = g.Rows.Add(false, j.Settled ? "Settled" : "", j.JobId,
                    j.Date.ToString("MM/dd/yyyy"), address, j.Percent.ToString("0") + "%",
                    Money(j.Total), Money(j.Parts), Money(0), Money(j.Cash), Money(j.Credit),
                    Money(j.Check), Money(0), Money(0), Money(j.Profit), Money(j.Balance));
                g.Rows[i].Tag = j.JobId;
                g.Rows[i].Cells["Invoice"].Style.ForeColor = Color.Green;
                g.Rows[i].Cells["Job"].Style.ForeColor = Color.Blue;
            }

            if (jobs.Count > 0)
            {
                // Yellow totals row
                var row = g.Rows[g.Rows.Add()];
                row.Cells[0] = new DataGridViewTextBoxCell { Value = "" };
                row.Cells[0].ReadOnly = true;
                decimal[] totals = { jobs.Sum(j => j.Total), jobs.Sum(j => j.Parts), 0,
                    jobs.Sum(j => j.Cash), jobs.Sum(j => j.Credit), jobs.Sum(j => j.Check), 0, 0,
                    jobs.Sum(j => j.Profit), jobs.Sum(j => j.Balance) };
                for (int c = 0; c < totals.Length; c++) row.Cells[c + 6].Value = Money(totals[c]);
                row.DefaultCellStyle.BackColor = Color.Yellow;
                row.DefaultCellStyle.Font = new Font(g.Font, FontStyle.Bold);
            }

            // Nothing to show: hide the buttons and table
            flpCardButtons.Visible = dgvPayments.Visible = jobs.Count > 0;
            pnlTechCard.Height = pnlCardHolder.Height + pnlTechRows.Height + (jobs.Count > 0 ? 440 : 0);
            g.ClearSelection();
            UpdateButtons();
        }

        private IEnumerable<DataGridViewRow> JobRows() =>
            dgvPayments.Rows.Cast<DataGridViewRow>().Where(r => r.Tag != null);

        private void CheckAll(bool value)
        {
            dgvPayments.EndEdit();
            foreach (var r in JobRows()) r.Cells[0].Value = value;
        }

        private void UpdateButtons()
        {
            bool any = JobRows().Any(x => Convert.ToBoolean(x.Cells[0].Value));
            btnDeselectAll.Enabled = btnOpenJobs.Enabled = any;
            btnSettleSelected.Enabled = btnUnsettleSelected.Enabled = any;
        }

        private void SetSelected(bool settled)
        {
            dgvPayments.EndEdit();
            Settle(JobRows().Where(r => Convert.ToBoolean(r.Cells[0].Value)), settled);
        }

        private void Settle(IEnumerable<DataGridViewRow> rows, bool settled)
        {
            var ids = rows.Select(r => (int)r.Tag).ToList();
            paymentsRepo.SetSettled(ids, settled, AppServices.Me);
            LoadPaymentJobs(selectedTechId);
        }
    }
}