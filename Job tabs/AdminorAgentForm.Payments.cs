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
        private readonly Panel pnlTechRows = new Panel { Dock = DockStyle.Top };

        private static readonly DateTime FirstDate = new DateTime(2000, 1, 1);
        private static readonly DateTime LastDate = new DateTime(2100, 1, 1);

        // Call once, right after InitializeComponent()
        private void InitPayments()
        {
            // Hide the designer samples; each technician gets their own copy in code
            pnlCardInfo.Visible = false;
            pnlCardsTotal.Visible = false;
            flpCardButtons.Visible = false;

            pnlTechCard.Controls.Add(pnlTechRows);
            pnlTechCard.Controls.SetChildIndex(pnlTechRows, pnlTechCard.Controls.GetChildIndex(pnlCardInfo));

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

        private static string Money(decimal v) => "$" + v.ToString("0.00");

        private void ShowTechnicians()
        {
            var techs = paymentsRepo.GetTechnicians(FirstDate, LastDate, txtBoxAlltechAndCompHolder.Text);
            lblTechnicianHolder.Text = $"Technicians ({techs.Count})";

            foreach (var old in pnlTechRows.Controls.Cast<Control>().ToList()) old.Dispose();

            int height = 0;
            foreach (var t in techs)
            {
                var section = BuildSection(t);
                pnlTechRows.Controls.Add(section);
                section.BringToFront();   // keeps the list in name order
                height += section.Height;
            }
            pnlTechRows.Height = height;
            pnlTechCard.Height = pnlCardHolder.Height + height;
        }

        // One technician: name row, buttons, job table with yellow totals
        private Panel BuildSection(TechnicianSummary tech)
        {
            var bold = new Font("Segoe UI", 11F, FontStyle.Bold);
            var info = new Panel { Dock = DockStyle.Top, Height = 60 };
            info.Controls.Add(new Label { Text = tech.Name, AutoSize = true, Font = bold, Location = new Point(24, 14) });
            info.Controls.Add(new Label { Text = tech.Phone, AutoSize = true, ForeColor = Color.Gray, Location = new Point(24, 34) });
            var count = new Label { Text = tech.Jobs.ToString(), AutoSize = true, Font = bold, Location = new Point(648, 21) };
            var email = new LinkLabel { Text = "Email", AutoSize = true, Font = bold, Location = new Point(902, 22) };
            email.LinkClicked += async (s, e) => await EmailTechnicians(new List<TechnicianSummary> { tech });
            info.Controls.Add(count);
            info.Controls.Add(email);

            var jobs = paymentsRepo.GetJobs(tech.TechnicianId, FirstDate, LastDate);
            var grid = BuildGrid(jobs);
            var buttons = BuildButtons(grid);

            var section = new Panel { Dock = DockStyle.Top };
            section.Controls.Add(grid);      // added bottom first, because of docking
            section.Controls.Add(buttons);
            section.Controls.Add(info);
            section.Height = info.Height + buttons.Height + grid.Height;
            return section;
        }

        private FlowLayoutPanel BuildButtons(DataGridView grid)
        {
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
            Button Add(string text, int width, Action click)
            {
                var b = new Button
                {
                    Text = text,
                    Size = new Size(width, 28),
                    Margin = new Padding(8, 7, 8, 7),
                    UseVisualStyleBackColor = true,
                    Enabled = false
                };
                b.Click += (s, e) => click();
                bar.Controls.Add(b);
                return b;
            }

            var selectAll = Add("Select All", 83, () => CheckAll(grid, true));
            var deselect = Add("Deselect All", 83, () => CheckAll(grid, false));
            Add("Open Jobs", 83, () => { });   // not connected yet, stays grey
            var settle = Add("Settle Selected", 110, () => Settle(Checked(grid), true));
            var unsettle = Add("Unsettle Selected", 130, () => Settle(Checked(grid), false));
            var settleAll = Add("Settle All", 83, () => Settle(JobRows(grid), true));
            var unsettleAll = Add("Unsettle All", 83, () => Settle(JobRows(grid), false));

            selectAll.Enabled = settleAll.Enabled = unsettleAll.Enabled = JobRows(grid).Any();
            grid.CellValueChanged += (s, e) =>
                deselect.Enabled = settle.Enabled = unsettle.Enabled = Checked(grid).Any();
            return bar;
        }

        private DataGridView BuildGrid(List<PaymentRow> jobs)
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Top,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                ScrollBars = ScrollBars.None,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 28,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(65, 105, 170);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 190);
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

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

            foreach (var j in jobs)
            {
                var comma = j.Address.IndexOf(',');
                var address = comma < 0 ? j.Address
                    : j.Address.Substring(0, comma) + "\n" + j.Address.Substring(comma + 1).Trim();
                int i = g.Rows.Add(false, j.Settled ? "Settled" : "", j.JobId,
                    j.Date.ToString("MM/dd/yyyy"), address, j.Percent.ToString("0") + "%",
                    Money(j.Total), Money(j.Parts), Money(0), Money(j.Cash), Money(j.Credit),
                    Money(j.Check), Money(0), Money(0), Money(j.Profit), Money(j.Balance));
                g.Rows[i].Height = 80;
                g.Rows[i].Tag = j.JobId;
                g.Rows[i].Cells["Invoice"].Style.ForeColor = Color.Green;
                g.Rows[i].Cells["Job"].Style.ForeColor = Color.Blue;
            }

            // No jobs: one empty pale yellow row above the totals
            if (jobs.Count == 0)
            {
                var empty = g.Rows[g.Rows.Add()];
                empty.Height = 32;
                empty.Cells[0] = new DataGridViewTextBoxCell { Value = "" };
                empty.Cells[0].ReadOnly = true;
            }

            // Yellow totals row, shown for every technician
            var row = g.Rows[g.Rows.Add()];
            row.Height = 24;
            row.Cells[0] = new DataGridViewTextBoxCell { Value = "" };
            row.Cells[0].ReadOnly = true;
            decimal[] totals = { jobs.Sum(j => j.Total), jobs.Sum(j => j.Parts), 0,
                jobs.Sum(j => j.Cash), jobs.Sum(j => j.Credit), jobs.Sum(j => j.Check), 0, 0,
                jobs.Sum(j => j.Profit), jobs.Sum(j => j.Balance) };
            for (int c = 0; c < totals.Length; c++) row.Cells[c + 6].Value = Money(totals[c]);
            row.DefaultCellStyle.BackColor = Color.Yellow;
            row.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            g.Height = g.ColumnHeadersHeight + g.Rows.Cast<DataGridViewRow>().Sum(x => x.Height) + 3;
            g.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (g.IsCurrentCellDirty) g.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            g.SelectionChanged += (s, e) => g.ClearSelection();
            return g;
        }

        private static IEnumerable<DataGridViewRow> JobRows(DataGridView g) =>
            g.Rows.Cast<DataGridViewRow>().Where(r => r.Tag != null);

        private static IEnumerable<DataGridViewRow> Checked(DataGridView g) =>
            JobRows(g).Where(r => Convert.ToBoolean(r.Cells[0].Value));

        private static void CheckAll(DataGridView g, bool value)
        {
            g.EndEdit();
            foreach (var r in JobRows(g)) r.Cells[0].Value = value;
        }

        private void Settle(IEnumerable<DataGridViewRow> rows, bool settled)
        {
            var ids = rows.Select(r => (int)r.Tag).ToList();
            paymentsRepo.SetSettled(ids, settled, AppServices.Me);
            // Reload after the click has finished, since the clicked button is replaced
            BeginInvoke(new Action(ShowTechnicians));
        }
    }
}