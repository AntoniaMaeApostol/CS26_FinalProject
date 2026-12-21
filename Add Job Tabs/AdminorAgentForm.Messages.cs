using GarageDoor.Domain.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Garage_Door_Services 
{
    public partial class AdminorAgentForm
    {

        private const int PageSize = 20;

        private static readonly Color MsgAccent = Color.SteelBlue;
        private static readonly Color MsgCard = Color.White;

        private readonly List<Job> _messageJobs = new();
        private DateTime? _lastHeadingDate;
        private bool _hasMore;
        private bool _layingOut;

        private Button _btnLoadMore = null!;
        private Font _msgFont = null!;
        private Font _headingFont = null!;
        private Font _buttonFont = null!;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd, int msg, IntPtr wParam, int[] lParam);

        private const int EM_SETTABSTOPS = 0x00CB;

        // ============ SET UP ============
        private void InitMessagesTab()
        {
            _msgFont = new Font(Font.FontFamily, 10F);
            _headingFont = new Font(Font.FontFamily, 10.5F, FontStyle.Bold);
            _buttonFont = new Font(Font.FontFamily, 9.5F, FontStyle.Bold);

            // Place flpMessages directly inside the Messages tab
            TabPage messagesPage = tabMain.TabPages[2];

            if (flpMessages.Parent != messagesPage)
            {
                flpMessages.Parent?.Controls.Remove(flpMessages);
                messagesPage.Controls.Add(flpMessages);
            }

            flpMessages.Dock = DockStyle.Fill;
            flpMessages.BringToFront();

            flpMessages.Dock = DockStyle.Fill;
            flpMessages.FlowDirection = FlowDirection.TopDown;
            flpMessages.WrapContents = false;
            flpMessages.AutoScroll = true;
            flpMessages.Padding = new Padding(10);
            flpMessages.Visible = true;

            _btnLoadMore = new Button
            {
                Text = "Load More",
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = MsgAccent,
                Font = _buttonFont,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 4, 0, 10)
            };

            _btnLoadMore.FlatAppearance.BorderColor = MsgAccent;
            _btnLoadMore.Click += btnLoadMore_Click;

            flpMessages.SizeChanged += (s, e) => ResizeMessageControls();

            tabMain.SelectedIndexChanged += (s, e) =>
            {
                if (tabMain.SelectedTab == tabMessages)
                    RefreshMessages();
            };

            RefreshMessages();
        }

        // ============ LOADING ============
        private void RefreshMessages()
        {
            try
            {
                int take = Math.Max(PageSize, _messageJobs.Count);

                IReadOnlyList<Job> jobs =
                    AppServices.Jobs.GetJobsNewestFirst(
                        AppServices.Me, take + 1);

                _hasMore = jobs.Count > take;

                _messageJobs.Clear();
                _messageJobs.AddRange(jobs.Take(take));

                RenderMessages();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Messages Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLoadMore_Click(object? sender, EventArgs e)
        {
            var fresh = new List<Job>();

            if (!UiHelper.Try(() =>
            {
                var page = AppServices.Jobs.GetJobsNewestFirst(
                    AppServices.Me,
                    PageSize + 1,
                    _messageJobs.LastOrDefault());

                _hasMore = page.Count > PageSize;

                fresh.AddRange(
                    page.Take(PageSize).Where(j =>
                        _messageJobs.All(x => x.JobId != j.JobId)));
            }))
                return;

            _messageJobs.AddRange(fresh);

            flpMessages.SuspendLayout();

            flpMessages.Controls.Remove(_btnLoadMore);

            AppendMessages(fresh);

            if (_hasMore)
                flpMessages.Controls.Add(_btnLoadMore);

            flpMessages.ResumeLayout(true);

            ResizeMessageControls();
        }

        // ============ DRAWING ============
        private void RenderMessages()
        {
            flpMessages.SuspendLayout();

            ClearMessageControls();

            _lastHeadingDate = null;

            if (_messageJobs.Count == 0)
            {
                flpMessages.Controls.Add(new Label
                {
                    Text = "No jobs yet. Save a job and it will appear here.",
                    AutoSize = false,
                    Height = 60,
                    ForeColor = Color.DimGray,
                    Font = _msgFont,
                    TextAlign = ContentAlignment.MiddleCenter
                });
            }
            else
            {
                AppendMessages(_messageJobs);
            }

            if (_hasMore)
                flpMessages.Controls.Add(_btnLoadMore);

            flpMessages.ResumeLayout(true);

            ResizeMessageControls();

            flpMessages.AutoScrollPosition = new Point(0, 0);
        }

        private void ClearMessageControls()
        {
            flpMessages.Controls.Remove(_btnLoadMore);

            foreach (Control c in flpMessages.Controls.Cast<Control>().ToList())
            {
                flpMessages.Controls.Remove(c);
                c.Dispose();
            }
        }

        private void AppendMessages(IEnumerable<Job> jobs)
        {
            foreach (var job in jobs)
            {
                DateTime created = job.Audit.CreatedAt.Date;

                if (_lastHeadingDate != created)
                {
                    flpMessages.Controls.Add(MakeHeading(created));
                    _lastHeadingDate = created;
                }

                var card = MakeCard(job);

                flpMessages.Controls.Add(card);
            }
        }

        private Label MakeHeading(DateTime date)
        {
            return new Label
            {
                Text = DateHeading(date),
                AutoSize = false,
                Height = 32,
                BackColor = MsgAccent,
                ForeColor = Color.White,
                Font = _headingFont,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Margin = new Padding(0, 6, 0, 8)
            };
        }

        private static string DateHeading(DateTime date)
        {
            string full = date.ToString(
                "MMMM d, yyyy",
                CultureInfo.InvariantCulture);

            if (date.Date == DateTime.Today)
                return $"TODAY ({full})";

            if (date.Date == DateTime.Today.AddDays(-1))
                return $"YESTERDAY ({full})";

            return full;
        }

        // ============ JOB CARD ============
        private Panel MakeCard(Job job)
        {
            var card = new Panel
            {
                BackColor = MsgCard,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 10),
                Tag = job.JobId
            };

            var box = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                WordWrap = true,
                ScrollBars = ScrollBars.None,
                BorderStyle = BorderStyle.None,
                BackColor = MsgCard,
                TabStop = false,
                Font = _msgFont,
                Text = BuildMessageText(job)
            };

            box.HandleCreated += (s, e) =>
                SendMessage(
                    box.Handle,
                    EM_SETTABSTOPS,
                    (IntPtr)1,
                    new[] { 60 });

            var edit = new Button
            {
                Text = "Edit Job",
                Width = 100,
                Height = 34,
                FlatStyle = FlatStyle.Flat,
                BackColor = MsgAccent,
                ForeColor = Color.White,
                Font = _buttonFont,
                Cursor = Cursors.Hand
            };

            edit.FlatAppearance.BorderSize = 0;

            int jobId = job.JobId;

            edit.Click += (s, e) => EditJobFromMessages(jobId);

            card.Controls.Add(box);
            card.Controls.Add(edit);

            return card;
        }

        private static string BuildMessageText(Job job)
        {
            Customer c = job.Customer;

            Appointment? appt =
                job.Appointments.LastOrDefault(a => !a.IsCancelled);

            string appointment = appt is null
                ? "Not scheduled"
                : $"{appt.AppointmentDate:dddd, MMMM d, yyyy}      " +
                  $"{DateTime.Today.Add(appt.StartTime):t} - " +
                  $"{DateTime.Today.Add(appt.EndTime):t}";

            string notes = string.IsNullOrWhiteSpace(job.JobNotes)
                ? "-"
                : job.JobNotes.Replace("\r\n", "\n")
                    .Replace("\n", Environment.NewLine + "\t");

            return string.Join(Environment.NewLine, new[]
            {
                $"Job #{job.JobId}",
                $"Company:\t{Or(job.CompanyName)}",
                $"Customer:\t{c.CustomerName}",
                $"Phone:\t{c.PhoneNumber}",
                $"Phone 2:\t{Or(c.Phone2)}",
                $"Address:\t{Or(c.GetFullAddress())}",
                $"Job:\t{job.JobDescription}",
                $"Appointment:\t{appointment}",
                $"Notes:\t{notes}"
            });
        }

        private static string Or(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : value;
        }

        // ============ SIZING ============
        private void ResizeMessageControls()
        {
            if (_layingOut)
                return;

            _layingOut = true;

            try
            {
                int w = Math.Max(
                    300,
                    flpMessages.ClientSize.Width
                    - flpMessages.Padding.Horizontal
                    - SystemInformation.VerticalScrollBarWidth);

                flpMessages.SuspendLayout();

                foreach (Control c in flpMessages.Controls)
                {
                    if (c is Panel card)
                        LayoutCard(card, w);
                    else
                        c.Width = w;
                }

                flpMessages.ResumeLayout(true);
            }
            finally
            {
                _layingOut = false;
            }
        }

        private static void LayoutCard(Panel card, int width)
        {
            var box = card.Controls.OfType<TextBox>().First();
            var edit = card.Controls.OfType<Button>().First();

            card.Width = width;

            edit.Left = card.ClientSize.Width - edit.Width - 12;
            edit.Top = 10;

            box.Left = 12;
            box.Top = 10;
            box.Width = Math.Max(150, edit.Left - box.Left - 12);

            int lines = box.GetLineFromCharIndex(box.TextLength) + 1;

            box.Height = lines * box.Font.Height + 6;

            card.Height = Math.Max(box.Bottom, edit.Bottom) + 10;
        }

        // ============ EDIT JOB ============
        private void EditJobFromMessages(int jobId)
        {
            Job? job = null;

            if (!UiHelper.Try(() =>
                job = AppServices.Jobs.GetJob(AppServices.Me, jobId)))
                return;

            _isEditingJob = true;

            ShowJob(job!);
            tabMain.SelectedTab = tabAddJob;

            _isEditingJob = false;
        }

    }
}
