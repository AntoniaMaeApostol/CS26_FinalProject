using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;

namespace Garage_Door_Services
{
    // Settings -> Jobs: the list of all jobs with a search box, status buttons and a Delete button.
    // It reuses JobRow, ToRow, StatusText, StatusAccent, Tint and StyleChip from AdminorAgentForm.JobList.cs,
    // so it looks exactly like the Jobs tab.
    public partial class AdminorAgentForm
    {
        private List<Job> _settingsJobs = new();
        private JobStatus? _settingsStatusFilter;                  // null = all jobs
        private readonly Dictionary<JobStatus, Button> _settingsChips = new();

        // Call once, on the line right after InitJobsTab();
        private void InitSettingsJobsTab()
        {
            // --- grid: which column shows which JobRow property ---
            dgvJobs.AutoGenerateColumns = false;
            // the last number is the column's share of the width (bigger = wider)
            MapSettingsJobColumn("colDate", nameof(JobRow.Date), 12);
            MapSettingsJobColumn("colStatus", nameof(JobRow.Status), 10);
            MapSettingsJobColumn("colJob", nameof(JobRow.JobName), 14);
            MapSettingsJobColumn("colClient", nameof(JobRow.Client), 14);
            MapSettingsJobColumn("colLocation", nameof(JobRow.Location), 20);
            MapSettingsJobColumn("colDescription", nameof(JobRow.Description), 12);
            MapSettingsJobColumn("colTechnician", nameof(JobRow.Technician), 12);
            MapSettingsJobColumn("colNotes", nameof(JobRow.Notes), 18);
            dgvJobs.Columns["colDate"]!.DefaultCellStyle.Format = "MMM d, yyyy";

            // the Delete column keeps a fixed, narrow width; the other columns share the rest
            var deleteColumn = dgvJobs.Columns["colDelete"]
                ?? throw new InvalidOperationException(
                    "dgvJobs has no column named 'colDelete'. Open Edit Columns and check the Name.");
            deleteColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            deleteColumn.MinimumWidth = 90;
            deleteColumn.Width = 90;
            deleteColumn.Resizable = DataGridViewTriState.False;
            if (deleteColumn is DataGridViewButtonColumn deleteButton)
            {
                deleteButton.FlatStyle = FlatStyle.Flat;           // needed for the button to take our colors
                deleteButton.Text = "Delete";
                deleteButton.UseColumnTextForButtonValue = true;
            }

            // every row is tinted with its status color, like the Jobs tab
            dgvJobs.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvJobs.Rows[e.RowIndex].DataBoundItem is not JobRow row) return;
                if (dgvJobs.Columns[e.ColumnIndex].Name == "colDelete")
                {
                    // one color for every Delete button (otherwise the row/alternating-row/selection colors leak in)
                    e.CellStyle.BackColor = Color.FromArgb(248, 215, 215);
                    e.CellStyle.ForeColor = Color.FromArgb(160, 40, 45);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(240, 180, 180);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(160, 40, 45);
                    return;
                }

                Color accent = StatusAccent(row.StatusValue);
                e.CellStyle.BackColor = Tint(accent, 0.85);
                e.CellStyle.SelectionBackColor = Tint(accent, 0.55);
                e.CellStyle.SelectionForeColor = Color.Black;
                if (dgvJobs.Columns[e.ColumnIndex].Name == "colStatus")
                {
                    e.CellStyle.ForeColor = accent;
                    e.CellStyle.Font = _fBold;
                }
            };
            dgvJobs.CellContentClick += dgvJobs_DeleteClick;

            // --- status buttons ---
            _settingsChips[JobStatus.Pending] = btnJobPending;
            _settingsChips[JobStatus.InProgress] = btnJobInProgress;
            _settingsChips[JobStatus.Scheduled] = btnJobScheduled;
            _settingsChips[JobStatus.Closed] = btnJobClosed;
            _settingsChips[JobStatus.Cancelled] = btnJobCancelled;

            btnJobAll.Tag = JobsHeaderBlue;                        // StyleChip reads the accent color from Tag
            SizeSettingsChip(btnJobAll);
            btnJobAll.Click += (s, e) => { _settingsStatusFilter = null; ShowSettingsJobs(); };

            foreach (var (status, chip) in _settingsChips)
            {
                chip.Tag = StatusAccent(status);
                SizeSettingsChip(chip);
                var captured = status;
                chip.Click += (s, e) => { _settingsStatusFilter = captured; ShowSettingsJobs(); };
            }

            // --- search: live while typing; the button and Enter just apply it again ---
            txtSearchJobs.TextChanged += (s, e) => ShowSettingsJobs();
            btnSearchJobs.Click += (s, e) => ShowSettingsJobs();
            txtSearchJobs.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;                         // no "ding"
                ShowSettingsJobs();
            };

            // --- reload the jobs whenever this tab is opened ---
            tabMain.SelectedIndexChanged += (s, e) =>
            {
                if (tabMain.SelectedTab == tabSettings && tabSettings_ControlTabs.SelectedTab == tabSettings_Jobs)
                    RefreshSettingsJobs();
            };
            tabSettings_ControlTabs.SelectedIndexChanged += (s, e) =>
            {
                if (tabSettings_ControlTabs.SelectedTab == tabSettings_Jobs)
                    RefreshSettingsJobs();
            };
        }

        private void MapSettingsJobColumn(string columnName, string propertyName, float widthWeight)
        {
            var column = dgvJobs.Columns[columnName]
                ?? throw new InvalidOperationException(
                    $"dgvJobs has no column named '{columnName}'. Open Edit Columns and check the Name.");
            column.DataPropertyName = propertyName;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.FillWeight = widthWeight;
        }

        // same size and font as the status buttons in the Jobs tab; too small a button cuts the text off,
        // especially the active one, which has a thicker border
        private void SizeSettingsChip(Button chip)
        {
            chip.AutoSize = false;
            chip.Size = new Size(118, 32);
            chip.Font = _fSmallBold;
            chip.FlatStyle = FlatStyle.Flat;
            chip.UseVisualStyleBackColor = false;
            chip.Cursor = Cursors.Hand;
            chip.TabStop = false;
        }

        // loads every job from the business layer, then draws the list
        private void RefreshSettingsJobs()
        {
            IReadOnlyList<Job> jobs = Array.Empty<Job>();
            if (!UiHelper.Try(() => jobs = AppServices.Jobs.SearchJobs(AppServices.Me))) return;

            _settingsJobs = jobs.OrderByDescending(j => j.JobDate)
                                .ThenByDescending(j => j.Audit.CreatedAt)
                                .ThenByDescending(j => j.JobId)
                                .ToList();
            ShowSettingsJobs();
        }

        // applies the status button and the search text to the loaded jobs
        private void ShowSettingsJobs()
        {
            // the counts on the buttons ignore the search text, like in the Jobs tab
            var counts = _settingsJobs.GroupBy(j => j.JobStatus).ToDictionary(g => g.Key, g => g.Count());

            btnJobAll.Text = $"All ({_settingsJobs.Count})";
            StyleChip(btnJobAll, _settingsStatusFilter is null);
            foreach (var (status, chip) in _settingsChips)
            {
                chip.Text = $"{StatusText(status)} ({counts.GetValueOrDefault(status)})";
                StyleChip(chip, _settingsStatusFilter == status);
            }

            string text = txtSearchJobs.Text.Trim();
            List<JobRow> rows = _settingsJobs
                .Where(j => _settingsStatusFilter is null || j.JobStatus == _settingsStatusFilter)
                .Select(ToRow)
                .Where(r => RowMatches(r, text))
                .ToList();

            string name = _settingsStatusFilter is null ? "All Jobs" : StatusText(_settingsStatusFilter.Value);
            lblAllJobs.Text = $"{name} ({rows.Count})";
            dgvJobs.DataSource = rows;
        }

        // the search looks at what the table shows
        private static bool RowMatches(JobRow r, string text)
        {
            if (text.Length == 0) return true;
            bool Has(string? s) => s != null && s.Contains(text, StringComparison.OrdinalIgnoreCase);

            return Has(r.Date.ToString("MMM d, yyyy")) || Has(r.Status) || Has(r.JobName) || Has(r.Client)
                || Has(r.Location) || Has(r.Description) || Has(r.Technician) || Has(r.Notes);
        }

        private void dgvJobs_DeleteClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;                                          // header row
            if (dgvJobs.Columns[e.ColumnIndex].Name != "colDelete") return;      // not the Delete button
            if (dgvJobs.Rows[e.RowIndex].DataBoundItem is not JobRow row) return;

            var answer = MessageBox.Show(
                $"Delete job #{row.JobId} for {row.Client}?\n\n" +
                "Its appointments, billing and history will be deleted too. This cannot be undone.\n\n" +
                "If you only want to stop the job, cancel it instead.",
                "Delete job", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);                                // "No" is the default
            if (answer != DialogResult.Yes) return;

            if (UiHelper.Try(() => AppServices.Jobs.DeleteJob(AppServices.Me, row.JobId)))
                RefreshSettingsJobs();
        }
    }
}