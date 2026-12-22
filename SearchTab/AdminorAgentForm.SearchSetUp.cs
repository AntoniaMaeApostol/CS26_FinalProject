
using GarageDoor.Business.Managers;
using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Garage_Door_Services
{
    public partial class AdminorAgentForm
    {
        private void InitSearchTab()
        {
            _searchBold = new Font(Font.FontFamily, 9.5F, FontStyle.Bold);

            // DATE FILTERS
            foreach (var box in new Control[] { SearchFrom, SearchTo })
            {
                if (box is DateTimePicker picker)
                {
                    picker.Format = DateTimePickerFormat.Short;
                    picker.ShowCheckBox = true;
                    picker.Checked = false;
                }

                btnSearch.Click -= btnSearch_Search_Click;
                btnSearch.Click += btnSearch_Search_Click;
            }

            // DATE TYPE
            BindCombo(cboSearchDateType,
                new List<KeyValuePair<string, JobSearchDateType>>
                {
                    new("Job Date", JobSearchDateType.JobDate),
                    new("Appointment Date", JobSearchDateType.AppointmentDate),
                    new("Date Created", JobSearchDateType.DateCreated),
                    new("Last Updated", JobSearchDateType.LastUpdated)
                });

            _searchTip.SetToolTip(
                cboSearchDateType,
                "Job Date = the date entered on Add Job\n" +
                "Appointment Date = the scheduled visit\n" +
                "Date Created = when the job was first saved\n" +
                "Last Updated = when it was last changed"
            );

            // STATUS FILTER
            var statuses = new List<KeyValuePair<string, JobStatus?>>
            {
                new("All statuses", null)
            };

            foreach (var status in Enum.GetValues<JobStatus>())
            {
                statuses.Add(new(StatusText(status), status));
            }

            BindCombo(comboBoxSearch_Status, statuses);

            // SHOW FILTER
            BindCombo(comboBoxSearch_Show,
                new List<KeyValuePair<string, JobShowFilter>>
                {
                    new("All jobs", JobShowFilter.AllJobs),
                    new("Open jobs", JobShowFilter.OpenJobs),
                    new("Completed jobs", JobShowFilter.CompletedJobs),
                    new("Cancelled jobs", JobShowFilter.CancelledJobs),
                    new("With appointment", JobShowFilter.WithAppointment),
                    new("No appointment", JobShowFilter.WithoutAppointment),
                    new("No technician", JobShowFilter.NoTechnician),
                    new("Balance due", JobShowFilter.BalanceDue)
                });

            // TECHNICIANS
            LoadSearchTechnicians();

            // JOB DESCRIPTION AUTOCOMPLETE
            var descriptions = new AutoCompleteStringCollection();
            descriptions.AddRange(Enum.GetNames<JobDescription>());

            txtSearchItem.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtSearchItem.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtSearchItem.AutoCompleteCustomSource = descriptions;

            // PRESS ENTER TO SEARCH
            foreach (var box in SearchTextBoxes())
            {
                box.KeyDown += (s, e) =>
                {
                    if (e.KeyCode != Keys.Enter)
                        return;

                    e.SuppressKeyPress = true;
                    RunSearch();
                };
            }

            // SEARCH BUTTON
            btnSearch.Click += (s, e) => RunSearch();

            // CLEAR BUTTON
            btnSearchClear.Click += (s, e) => ClearSearch();

            // CONFIGURE RESULTS GRID
            ConfigureSearchGrid();

            // REFRESH WHEN REOPENING SEARCH TAB
            tabMain.SelectedIndexChanged += (s, e) =>
            {
                if (tabMain.SelectedTab != tabSearch)
                    return;

                LoadSearchTechnicians();
                RefreshSearchResults();
            };

            // IMPORTANT:
            // Do not automatically search when opening the form.
            // Start with an empty results grid.
            ClearSearch();
        }

        // ==========================================
        // COMBO BOX
        // ==========================================

        private static void BindCombo<T>(
            ComboBox box,
            List<KeyValuePair<string, T>> items)
        {
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.DisplayMember = "Key";
            box.ValueMember = "Value";
            box.DataSource = items;

            if (items.Count > 0)
                box.SelectedIndex = 0;
        }

        // ==========================================
        // LOAD TECHNICIANS
        // ==========================================

        private void LoadSearchTechnicians()
        {
            object? keep = comboBoxSearch_Tech.SelectedValue;

            IReadOnlyList<Technician> techs = Array.Empty<Technician>();

            UiHelper.Try(() =>
            {
                techs = AppServices.Users.GetTechnicians();
            });

            var items = new List<KeyValuePair<string, int?>>
            {
                new("All technicians", null)
            };

            items.AddRange(
                techs.OrderBy(t => t.FullName)
                     .Select(t =>
                         new KeyValuePair<string, int?>(
                             t.FullName,
                             t.UserId))
            );

            BindCombo(comboBoxSearch_Tech, items);

            if (keep is int id)
                comboBoxSearch_Tech.SelectedValue = id;
        }

        // ==========================================
        // SEARCH TEXTBOXES
        // ==========================================

        private TextBox[] SearchTextBoxes()
        {
            return new[]
            {
                txtSearchJobId,
                txtSearchPhone,
                txtSearchCompany,
                txtSearchName,
                txtSearchAddress,
                txtSearchCity,
                txtSearchZip,
                txtSearchEmail,
                txtSearchItem
            };
        }

        // ==========================================
        // SEARCH RESULTS GRID
        // ==========================================

        private void ConfigureSearchGrid()
        {
            dgvSearch.AutoGenerateColumns = false;
            dgvSearch.Columns.Clear();

            dgvSearch.ReadOnly = true;
            dgvSearch.AllowUserToAddRows = false;
            dgvSearch.AllowUserToDeleteRows = false;
            dgvSearch.AllowUserToResizeRows = false;

            dgvSearch.RowHeadersVisible = false;
            dgvSearch.MultiSelect = false;

            dgvSearch.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSearch.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvSearch.ScrollBars = ScrollBars.Both;
            dgvSearch.BackgroundColor = Color.White;
            dgvSearch.BorderStyle = BorderStyle.None;

            dgvSearch.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvSearch.GridColor = Color.FromArgb(220, 220, 220);

            dgvSearch.EnableHeadersVisualStyles = false;

            dgvSearch.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvSearch.ColumnHeadersHeight = 34;
            dgvSearch.RowTemplate.Height = 30;

            dgvSearch.DefaultCellStyle.Padding =
                new Padding(4, 0, 4, 0);

            dgvSearch.DefaultCellStyle.WrapMode =
                DataGridViewTriState.False;

            // HEADER STYLE
            var hs = dgvSearch.ColumnHeadersDefaultCellStyle;

            hs.BackColor = JobsHeaderBlue;
            hs.SelectionBackColor = JobsHeaderBlue;
            hs.ForeColor = Color.White;
            hs.Font = _searchBold;

            hs.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            hs.Padding = new Padding(6, 0, 0, 0);

            // COLUMNS
            AddSearchColumn("Job ID", nameof(SearchRow.JobId), 65);
            AddSearchColumn("Job Date", nameof(SearchRow.JobDate), 105, "MMM d, yyyy");
            AddSearchColumn("Company Name", nameof(SearchRow.Company), 150);
            AddSearchColumn("Customer Name", nameof(SearchRow.CustomerName), 150);
            AddSearchColumn("Phone", nameof(SearchRow.Phone), 120);
            AddSearchColumn("Address", nameof(SearchRow.Address), 230);
            AddSearchColumn("City", nameof(SearchRow.City), 110);
            AddSearchColumn("Job Description", nameof(SearchRow.Description), 125);
            AddSearchColumn("Technician", nameof(SearchRow.Technician), 130);
            AddSearchColumn("Status", nameof(SearchRow.Status), 100);
            AddSearchColumn("Appointment Date", nameof(SearchRow.Appointment), 250);
            AddSearchColumn("Notes", nameof(SearchRow.Notes), 300);

            // STATUS COLORS
            dgvSearch.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0)
                    return;

                if (dgvSearch.Rows[e.RowIndex].DataBoundItem
                    is not SearchRow row)
                    return;

                Color accent = StatusAccent(row.StatusValue);

                e.CellStyle.BackColor = Tint(accent, 0.85);
                e.CellStyle.SelectionBackColor = Tint(accent, 0.55);
                e.CellStyle.SelectionForeColor = Color.Black;

                if (dgvSearch.Columns[e.ColumnIndex].DataPropertyName
                    == nameof(SearchRow.Status))
                {
                    e.CellStyle.ForeColor = accent;
                    e.CellStyle.Font = _searchBold;
                }
            };

            // DOUBLE-CLICK A RESULT TO OPEN JOB DETAILS
            dgvSearch.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0)
                    return;

                dgvSearch.CurrentCell =
                    dgvSearch.Rows[e.RowIndex].Cells[0];

                ViewSelectedSearchJob();
            };
        }

        private void AddSearchColumn(
            string header,
            string property,
            int width,
            string? format = null)
        {
            var col = new DataGridViewTextBoxColumn
            {
                HeaderText = header,
                DataPropertyName = property,
                Width = width,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };

            if (format != null)
                col.DefaultCellStyle.Format = format;

            dgvSearch.Columns.Add(col);
        }

        // run the search     

        private void RunSearch()
        {
            JobSearchCriteria? criteria = null;

            IReadOnlyList<Job> found = Array.Empty<Job>();

            if (!UiHelper.Try(() =>
            {
                criteria = ReadSearchCriteria();

                found = AppServices.Jobs.FindJobs(
                    AppServices.Me,
                    criteria
                );
            }))
            {
                return;
            }

            ShowSearchResults(criteria!, found);
        }

        // refresh last search

        private void RefreshSearchResults()
        {
            var criteria = _lastSearch;

            if (criteria is null)
                return;

            IReadOnlyList<Job> found = Array.Empty<Job>();

            if (!UiHelper.Try(() =>
            {
                found = AppServices.Jobs.FindJobs(
                    AppServices.Me,
                    criteria
                );
            }))
            {
                return;
            }

            ShowSearchResults(criteria, found);
        }

        // read search filters

        private JobSearchCriteria ReadSearchCriteria()
        {
            int? jobId = null;

            string idText =
                txtSearchJobId.Text.Trim().TrimStart('#');

            if (idText.Length > 0)
            {
                if (!int.TryParse(idText, out int id))
                    throw new ArgumentException(
                        "Job ID must be a number.");

                jobId = id;
            }

            return new JobSearchCriteria
            {
                From = ReadSearchDate(SearchFrom, "From"),
                To = ReadSearchDate(SearchTo, "To"),

                DateType =
                    cboSearchDateType.SelectedValue
                    is JobSearchDateType type
                    ? type
                    : JobSearchDateType.JobDate,

                JobId = jobId,

                Phone = txtSearchPhone.Text,
                Company = txtSearchCompany.Text,
                CustomerName = txtSearchName.Text,
                Address = txtSearchAddress.Text,
                City = txtSearchCity.Text,
                Zip = txtSearchZip.Text,
                Email = txtSearchEmail.Text,
                Item = txtSearchItem.Text,

                TechnicianId =
                    comboBoxSearch_Tech.SelectedValue is int techId
                    ? (int?)techId
                    : null,

                Status =
                    comboBoxSearch_Status.SelectedValue is JobStatus status
                    ? (JobStatus?)status
                    : null,

                Show =
                    comboBoxSearch_Show.SelectedValue is JobShowFilter show
                    ? show
                    : JobShowFilter.AllJobs
            };
        }

        // Read Data filters

        private static DateTime? ReadSearchDate(
            Control box,
            string label)
        {
            if (box is DateTimePicker picker)
            {
                return picker.Checked
                    ? (DateTime?)picker.Value.Date
                    : null;
            }

            string text = box.Text.Trim();

            if (text.Length == 0)
                return null;

            if (!DateTime.TryParse(text, out DateTime date))
            {
                throw new ArgumentException(
                    $"The {label} date is not a valid date " +
                    "(for example 12/21/2026).");
            }

            return date.Date;
        }

        // Displays Result

        private void ShowSearchResults(
            JobSearchCriteria criteria,
            IReadOnlyList<Job> found)
        {
            _lastSearch = criteria;

            int? keepId =
                (dgvSearch.CurrentRow?.DataBoundItem as SearchRow)?.JobId;

            _searchResults = found.ToList();

            var rows = _searchResults
                .Select(ToSearchRow)
                .ToList();

            dgvSearch.DataSource = rows;

            bool any = rows.Count > 0;

            lblSearchCount.ForeColor =
                any ? Color.Black : Color.Firebrick;

            lblSearchCount.Text = any
                ? $"{rows.Count} job(s) found."
                : "No matching jobs found. Change or clear the criteria and try again.";

            // KEEP PREVIOUSLY SELECTED JOB AFTER REFRESH
            if (any && keepId.HasValue)
            {
                foreach (DataGridViewRow row in dgvSearch.Rows)
                {
                    if (row.DataBoundItem is SearchRow sr
                        && sr.JobId == keepId.Value)
                    {
                        dgvSearch.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
        }

        // converts jobs to grid

        private static SearchRow ToSearchRow(Job j)
        {
            Appointment? appt =
                j.Appointments.LastOrDefault(a => !a.IsCancelled);

            return new SearchRow
            {
                JobId = j.JobId,
                StatusValue = j.JobStatus,
                JobDate = j.JobDate,

                Company = string.IsNullOrWhiteSpace(j.CompanyName)
                    ? "-"
                    : j.CompanyName,

                CustomerName = j.Customer.CustomerName,
                Phone = j.Customer.PhoneNumber,
                Address = j.Customer.Address,
                City = j.Customer.City,

                Description = j.JobDescription.ToString(),

                Technician = j.AssignedTech?.FullName ?? "Unassigned",

                Status = StatusText(j.JobStatus),

                Appointment = appt is null
                    ? "-"
                    : $"{appt.AppointmentDate:MMM d, yyyy} " +
                      $"({ClockText(appt.StartTime)} - {ClockText(appt.EndTime)})",

                Notes = j.JobNotes.Replace("\r", " ").Replace("\n", " ")
            };
        }

        //Clears Search

        private void ClearSearch()
        {
            // RESET DATE FILTERS
            foreach (var box in new Control[] { SearchFrom, SearchTo })
            {
                if (box is DateTimePicker picker)
                    picker.Checked = false;
                else
                    box.Text = "";
            }

            // RESET DROPDOWNS
            cboSearchDateType.SelectedIndex = 0;

            foreach (var box in SearchTextBoxes())
                box.Clear();

            comboBoxSearch_Tech.SelectedIndex = 0;
            comboBoxSearch_Status.SelectedIndex = 0;
            comboBoxSearch_Show.SelectedIndex = 0;

            // CLEAR PREVIOUS SEARCH
            _lastSearch = null;
            _searchResults = new List<Job>();

            // EMPTY GRID
            dgvSearch.DataSource = null;

            // RESET MESSAGE
            lblSearchCount.ForeColor = Color.Black;
            lblSearchCount.Text =
                "Enter your criteria and click Search.";

            txtSearchJobId.Focus();
        }

        // Selected Search Result

        private Job? SelectedSearchJob()
        {
            if (dgvSearch.CurrentRow?.DataBoundItem
                is not SearchRow row)
            {
                MessageBox.Show(
                    "Select a job in the results first.",
                    "Search"
                );

                return null;
            }

            return _searchResults.FirstOrDefault(
                j => j.JobId == row.JobId
            );
        }

        //Views Job Details
        private void ViewSelectedSearchJob()
        {
            Job? job = SelectedSearchJob();

            if (job != null)
                ShowJobDetails(job);
        }

        //button click event for search button
        private void btnSearch_Search_Click(object sender, EventArgs e)
        {
            RunSearch();
        }
    }
}
