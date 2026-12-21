using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Garage_Door_Services 
{
    public partial class AdminorAgentForm
    {
        //color scheme 
        private static readonly Color JobsHeaderBlue = Color.FromArgb(64, 102, 170);    // table and calendar headers
        private static readonly Color JobsHeaderBack = Color.FromArgb(211, 208, 200);   // the beige band above the table
        private static readonly Color CalTodayBack = Color.FromArgb(255, 244, 200);

        // one row of the Jobs List table
        public class JobRow
        {
            public int JobId { get; set; }
            public JobStatus StatusValue { get; set; }
            public DateTime Date { get; set; }
            public string Status { get; set; } = "";
            public string JobName { get; set; } = "";
            public string Client { get; set; } = "";
            public string Location { get; set; } = "";
            public string Description { get; set; } = "";
            public string Technician { get; set; } = "";
            public string Notes { get; set; } = "";
        }

        // job list state
        private List<Job> _allJobs = new();
        private JobStatus? _statusFilter;                         // null = all jobs
        private DataGridView _dgvJobs = null!;
        private Label _lblJobsFound = null!;
        private Label _lblJobsHeading = null!;
        private Button _chipAll = null!;
        private readonly Dictionary<JobStatus, Button> _chips = new();

        // calendar state
        private CalendarView _calView = CalendarView.Weekly;      // Monthly / Weekly / Daily
        private DateTime _calDate = DateTime.Today;               // any date inside the period on screen
        private IReadOnlyList<Appointment> _calAppointments = Array.Empty<Appointment>();
        private int _calTotalJobs;
        private bool _calLoaded;
        private Panel _calHeader = null!;
        private Panel _calBody = null!;
        private FlowLayoutPanel _calTitleFlow = null!;
        private Label _lblCalFound = null!, _lblCalTitle = null!, _lblCalCount = null!;
        private Button _btnPrev = null!, _btnNext = null!, _btnToday = null!, _btnTomorrow = null!;
        private Button _btnMonth = null!, _btnWeek = null!, _btnDay = null!;

        private Font _fSmall = null!, _fNormal = null!, _fBold = null!, _fSmallBold = null!, _fBig = null!, _fItalic = null!;

        // set up   
        private void InitJobsTab()
        {
            _fSmall = new Font(Font.FontFamily, 8.5F);
            _fNormal = new Font(Font.FontFamily, 9F);
            _fBold = new Font(Font.FontFamily, 9.5F, FontStyle.Bold);
            _fSmallBold = new Font(Font.FontFamily, 9F, FontStyle.Bold);
            _fBig = new Font(Font.FontFamily, 15F, FontStyle.Bold);
            _fItalic = new Font(Font.FontFamily, 11F, FontStyle.Italic);

            BuildJobsList();
            BuildCalendar();

            tabMain.SelectedIndexChanged += (s, e) => { if (tabMain.SelectedTab == tabJobs) RefreshJobViews(); };
            tabMain.SelectedIndexChanged += (s, e) => { if (tabMain.SelectedTab == tabJobs_JobList) RefreshJobViews(); };
        }

        private void RefreshJobViews()
        {
            if (tabMain.SelectedTab == tabJobs_Calendar) RefreshCalendar();
            else RefreshJobsList();
        }

        //List of Jobs
        private void BuildJobsList()
        {
            _lblJobsFound = new Label { Dock = DockStyle.Fill, Font = _fSmallBold, TextAlign = ContentAlignment.BottomCenter };
            _lblJobsHeading = new Label { Dock = DockStyle.Fill, Font = _fBig, TextAlign = ContentAlignment.MiddleCenter };

            // status filter buttons
            var chips = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Anchor = AnchorStyles.None,
                BackColor = Color.Transparent
            };

            _chipAll = MakeChip("All", JobsHeaderBlue);
            _chipAll.Click += (s, e) => SetStatusFilter(null);
            chips.Controls.Add(_chipAll);

            foreach (var status in Enum.GetValues<JobStatus>())
            {
                var chip = MakeChip(StatusText(status), StatusAccent(status));
                var captured = status;
                chip.Click += (s, e) => SetStatusFilter(captured);
                _chips[status] = chip;
                chips.Controls.Add(chip);
            }

            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 122,
                BackColor = JobsHeaderBack,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(8, 4, 8, 6)
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            header.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            header.Controls.Add(_lblJobsFound, 0, 0);
            header.Controls.Add(_lblJobsHeading, 0, 1);
            header.Controls.Add(chips, 0, 2);

            // the table
            _dgvJobs = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(220, 220, 220),
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 34
            };
            _dgvJobs.RowTemplate.Height = 30;
            _dgvJobs.DefaultCellStyle.Font = _fNormal;
            _dgvJobs.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _dgvJobs.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            var hs = _dgvJobs.ColumnHeadersDefaultCellStyle;           // blue header with white bold text
            hs.BackColor = JobsHeaderBlue;
            hs.SelectionBackColor = JobsHeaderBlue;
            hs.ForeColor = Color.White;
            hs.Font = _fBold;
            hs.Alignment = DataGridViewContentAlignment.MiddleLeft;
            hs.Padding = new Padding(6, 0, 0, 0);

            AddJobColumn("Date", nameof(JobRow.Date), 11, "MMM d, yyyy");
            AddJobColumn("Status", nameof(JobRow.Status), 10);
            AddJobColumn("Job", nameof(JobRow.JobName), 14);
            AddJobColumn("Client", nameof(JobRow.Client), 14);
            AddJobColumn("Location", nameof(JobRow.Location), 20);
            AddJobColumn("Description", nameof(JobRow.Description), 11);
            AddJobColumn("Technician", nameof(JobRow.Technician), 12);
            AddJobColumn("Notes", nameof(JobRow.Notes), 20);

            // every row is tinted with its status color 
            _dgvJobs.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || _dgvJobs.Rows[e.RowIndex].DataBoundItem is not JobRow row) return;
                Color accent = StatusAccent(row.StatusValue);
                e.CellStyle.BackColor = Tint(accent, 0.85);
                e.CellStyle.SelectionBackColor = Tint(accent, 0.55);
                e.CellStyle.SelectionForeColor = Color.Black;
                if (_dgvJobs.Columns[e.ColumnIndex].DataPropertyName == nameof(JobRow.Status))
                {
                    e.CellStyle.ForeColor = accent;
                    e.CellStyle.Font = _fBold;
                }
            };

            // double-click a job to open it in the Add Job tab (the existing Edit Job screen)
            _dgvJobs.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && _dgvJobs.Rows[e.RowIndex].DataBoundItem is JobRow row)
                    EditJobFromMessages(row.JobId);
            };

            pnlJobList.Controls.Add(_dgvJobs);        // the Fill control first, then the Top one
            pnlJobList.Controls.Add(header);
        }

        private void AddJobColumn(string header, string property, float weight, string? format = null)
        {
            var col = new DataGridViewTextBoxColumn
            {
                HeaderText = header,
                DataPropertyName = property,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (format != null) col.DefaultCellStyle.Format = format;
            _dgvJobs.Columns.Add(col);
        }

        private Button MakeChip(string text, Color accent) => new Button
        {
            Text = text,
            Width = 118,
            Height = 32,
            FlatStyle = FlatStyle.Flat,
            Font = _fSmallBold,
            Cursor = Cursors.Hand,
            Margin = new Padding(3, 2, 3, 2),
            Tag = accent,
            UseVisualStyleBackColor = false
        };

        private static void StyleChip(Button chip, bool active)
        {
            var accent = (Color)chip.Tag!;
            chip.FlatAppearance.BorderColor = accent;
            chip.FlatAppearance.BorderSize = active ? 3 : 1;
            chip.BackColor = active ? accent : Tint(accent, 0.8);
            chip.ForeColor = active ? Color.White : Color.Black;
        }

        // loads every job from the database and redraws counts and table
        private void RefreshJobsList()
        {
            IReadOnlyList<Job> jobs = Array.Empty<Job>();
            if (!UiHelper.Try(() => jobs = AppServices.Jobs.SearchJobs(AppServices.Me))) return;

            // newest first by the job's own date (not the creation date, not the appointment date)
            _allJobs = jobs.OrderByDescending(j => j.JobDate)
                           .ThenByDescending(j => j.Audit.CreatedAt)
                           .ThenByDescending(j => j.JobId)
                           .ToList();
            ShowJobsList();
        }

        private void SetStatusFilter(JobStatus? status)
        {
            _statusFilter = status;
            ShowJobsList();
        }

        private void ShowJobsList()
        {
            var counts = _allJobs.GroupBy(j => j.JobStatus).ToDictionary(g => g.Key, g => g.Count());

            _chipAll.Text = $"All ({_allJobs.Count})";
            StyleChip(_chipAll, _statusFilter is null);
            foreach (var (status, chip) in _chips)
            {
                chip.Text = $"{StatusText(status)} ({counts.GetValueOrDefault(status)})";
                StyleChip(chip, _statusFilter == status);
            }

            List<Job> shown = _statusFilter is null
                ? _allJobs
                : _allJobs.Where(j => j.JobStatus == _statusFilter).ToList();

            string name = _statusFilter is null ? "All Jobs" : StatusText(_statusFilter.Value);
            _lblJobsFound.Text = $"{_allJobs.Count} job(s) found.";
            _lblJobsHeading.Text = $"{name} ({shown.Count})";
            _dgvJobs.DataSource = shown.Select(ToRow).ToList();
        }

        private static JobRow ToRow(Job j) => new()
        {
            JobId = j.JobId,
            StatusValue = j.JobStatus,
            Date = j.JobDate,
            Status = StatusText(j.JobStatus),
            JobName = string.IsNullOrWhiteSpace(j.CompanyName) ? "-" : j.CompanyName,
            Client = j.Customer.CustomerName,
            Location = j.Customer.GetFullAddress(),
            Description = j.JobDescription.ToString(),
            Technician = j.AssignedTech?.FullName ?? "Unassigned",
            Notes = (j.JobNotes ?? "").Replace("\r", " ").Replace("\n", " ")
        };
    }
}
