using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Garage_Door_Services;
    public partial class AdminorAgentForm
    {
    private void BuildCalendar()
    {
        _calHeader = new Panel { Dock = DockStyle.Top, Height = 114, BackColor = JobsHeaderBack };
        _lblCalFound = new Label { Dock = DockStyle.Top, Height = 34, Font = _fSmallBold, TextAlign = ContentAlignment.BottomCenter };
        _lblCalTitle = new Label { AutoSize = true, Font = _fBig, Margin = new Padding(0) };
        _lblCalCount = new Label { AutoSize = true, Font = _fItalic, ForeColor = Color.Gray, Margin = new Padding(8, 8, 0, 0) };

        _calTitleFlow = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.Transparent,
            Top = 38
        };
        _calTitleFlow.Controls.Add(_lblCalTitle);
        _calTitleFlow.Controls.Add(_lblCalCount);
        _calHeader.Controls.Add(_calTitleFlow);
        _calHeader.Controls.Add(_lblCalFound);

        _btnPrev = NavButton("<", 48, (s, e) => CalNavigate(-1));
        _btnNext = NavButton(">", 48, (s, e) => CalNavigate(1));
        _btnToday = NavButton("Today", 80, (s, e) => { _calDate = DateTime.Today; RefreshCalendar(); });
        _btnTomorrow = NavButton("Tomorrow", 90, (s, e) => GoToDay(DateTime.Today.AddDays(1)));
        _btnMonth = NavButton("Month", 80, (s, e) => SetCalendarView(CalendarView.Monthly));
        _btnWeek = NavButton("Week", 80, (s, e) => SetCalendarView(CalendarView.Weekly));
        _btnDay = NavButton("Day", 80, (s, e) => SetCalendarView(CalendarView.Daily));
        _calHeader.Resize += (s, e) => LayoutCalendarHeader();

        _calBody = new Panel { Dock = DockStyle.Fill, BackColor = JobsHeaderBack, Padding = new Padding(4) };
        _calBody.SizeChanged += (s, e) =>               // responsive: redraw when the window is resized
        {
            if (_calLoaded && _calBody.Width > 50 && _calBody.Height > 50) RenderCalendar();
        };

        pnlCalTop.Controls.Add(_calBody);             // the Fill control first, then the Top one
        pnlCalTop.Controls.Add(_calHeader);
        LayoutCalendarHeader();
    }

    private Button NavButton(string text, int width, EventHandler click)
    {
        var b = new Button
        {
            Text = text,
            Width = width,
            Height = 28,
            Top = 76,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Color.Black,
            Font = _fNormal,
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 190);
        b.Click += click;
        _calHeader.Controls.Add(b);
        return b;
    }

    private void LayoutCalendarHeader()
    {
        _calTitleFlow.PerformLayout();
        _calTitleFlow.Left = Math.Max(0, (_calHeader.ClientSize.Width - _calTitleFlow.Width) / 2);

        _btnPrev.Left = 10;
        _btnNext.Left = _btnPrev.Right + 6;
        _btnToday.Left = _btnNext.Right + 30;
        _btnTomorrow.Left = _btnToday.Right + 12;

        _btnDay.Left = _calHeader.ClientSize.Width - _btnDay.Width - 10;
        _btnWeek.Left = _btnDay.Left - _btnWeek.Width - 6;
        _btnMonth.Left = _btnWeek.Left - _btnMonth.Width - 6;
    }

    // ---------- navigation ----------
    private void CalNavigate(int direction)
    {
        _calDate = _calView switch
        {
            CalendarView.Monthly => new DateTime(_calDate.Year, _calDate.Month, 1).AddMonths(direction),
            CalendarView.Weekly => _calDate.AddDays(7 * direction),
            _ => _calDate.AddDays(direction)
        };
        RefreshCalendar();
    }

    private void SetCalendarView(CalendarView view)
    {
        _calView = view;
        RefreshCalendar();
    }

    private void GoToDay(DateTime day)
    {
        _calDate = day.Date;
        _calView = CalendarView.Daily;
        RefreshCalendar();
    }

    // ---------- loading ----------
    // the dates that have to be fetched for the view on screen (the month grid also shows days of the neighbouring months)
    private void GetCalendarRange(out DateTime from, out DateTime to)
    {
        switch (_calView)
        {
            case CalendarView.Monthly:
                {
                    var first = new DateTime(_calDate.Year, _calDate.Month, 1);
                    from = first.AddDays(-(int)first.DayOfWeek);
                    to = from.AddDays(MonthRows(first) * 7 - 1);
                    break;
                }
            case CalendarView.Weekly:
                from = _calDate.Date.AddDays(-(int)_calDate.DayOfWeek);   // the Sunday of that week
                to = from.AddDays(6);
                break;
            default:
                from = to = _calDate.Date;
                break;
        }
    }

    private static int MonthRows(DateTime first) =>
        (int)Math.Ceiling((DateTime.DaysInMonth(first.Year, first.Month) + (int)first.DayOfWeek) / 7.0);

    // reads the appointments of the visible period from the database and redraws
    private void RefreshCalendar()
    {
        GetCalendarRange(out DateTime from, out DateTime to);

        IReadOnlyList<Appointment> items = Array.Empty<Appointment>();
        int total = 0;
        if (!UiHelper.Try(() =>
        {
            items = AppServices.Appointments.GetAppointmentsBetween(AppServices.Me, from, to);   // not cancelled, no duplicates
            total = AppServices.Jobs.SearchJobs(AppServices.Me).Count;
        })) return;

        _calAppointments = items;
        _calTotalJobs = total;
        _calLoaded = true;
        RenderCalendar();
    }

    // ---------- drawing ----------
    private void RenderCalendar()
    {
        UpdateCalendarHeader();

        _calBody.SuspendLayout();
        foreach (Control c in _calBody.Controls.Cast<Control>().ToList())
        {
            _calBody.Controls.Remove(c);
            c.Dispose();
        }

        switch (_calView)
        {
            case CalendarView.Monthly: BuildMonthView(); break;
            case CalendarView.Weekly: BuildWeekView(); break;
            default: BuildDayView(); break;
        }
        _calBody.ResumeLayout(true);

        foreach (var (button, view) in new[] { (_btnMonth, CalendarView.Monthly), (_btnWeek, CalendarView.Weekly), (_btnDay, CalendarView.Daily) })
            button.BackColor = _calView == view ? Color.FromArgb(222, 222, 222) : Color.White;
    }

    private void UpdateCalendarHeader()
    {
        var ci = CultureInfo.InvariantCulture;
        DateTime start, end;
        switch (_calView)
        {
            case CalendarView.Monthly:
                start = new DateTime(_calDate.Year, _calDate.Month, 1);
                end = start.AddMonths(1).AddDays(-1);
                _lblCalTitle.Text = start.ToString("MMMM yyyy", ci);                 // November 2026
                break;
            case CalendarView.Weekly:
                start = _calDate.Date.AddDays(-(int)_calDate.DayOfWeek);
                end = start.AddDays(6);
                _lblCalTitle.Text = WeekTitle(start, end);                           // November 15-21, 2026
                break;
            default:
                start = end = _calDate.Date;
                _lblCalTitle.Text = start.ToString("MMMM d, yyyy", ci);              // November 16, 2026
                break;
        }

        int jobs = _calAppointments.Where(a => a.AppointmentDate.Date >= start && a.AppointmentDate.Date <= end)
                                   .Select(a => a.Job.JobId).Distinct().Count();
        _lblCalCount.Text = jobs == 1 ? "(1 Job)" : $"({jobs} Jobs)";
        _lblCalFound.Text = $"{_calTotalJobs} job(s) found.";
        LayoutCalendarHeader();
    }

    private static string WeekTitle(DateTime start, DateTime end)
    {
        var ci = CultureInfo.InvariantCulture;
        const string dash = "\u2013";
        if (start.Year != end.Year)
            return start.ToString("MMMM d, yyyy", ci) + " " + dash + " " + end.ToString("MMMM d, yyyy", ci);
        if (start.Month != end.Month)
            return start.ToString("MMMM d", ci) + " " + dash + " " + end.ToString("MMMM d", ci) + ", " + end.Year;
        return start.ToString("MMMM", ci) + " " + start.Day + dash + end.Day + ", " + end.Year;
    }

    // ----- WEEK: seven columns, Sunday to Saturday -----
    private void BuildWeekView()
    {
        DateTime start = _calDate.Date.AddDays(-(int)_calDate.DayOfWeek);
        var byDay = _calAppointments.GroupBy(a => a.AppointmentDate.Date).ToDictionary(g => g.Key, g => g.ToList());

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 7, RowCount = 2, BackColor = JobsHeaderBack };
        for (int c = 0; c < 7; c++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        for (int c = 0; c < 7; c++)
        {
            DateTime day = start.AddDays(c);
            table.Controls.Add(DayHeader(day.ToString("ddd M/d", CultureInfo.InvariantCulture), day == DateTime.Today), c, 0);

            var column = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = day == DateTime.Today ? CalTodayBack : Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(2, 2, 2, 0),
                Padding = new Padding(3)
            };
            if (byDay.TryGetValue(day, out var items))
                foreach (var a in items) column.Controls.Add(EventCard(a, WeekEventText(a)));
            column.SizeChanged += (s, e) => ResizeEvents(column);
            table.Controls.Add(column, c, 1);
        }
        _calBody.Controls.Add(table);
    }

    private Label DayHeader(string text, bool highlight = false) => new Label
    {
        Text = text,
        Dock = DockStyle.Fill,
        BackColor = highlight ? Color.FromArgb(32, 64, 128) : JobsHeaderBlue,
        ForeColor = Color.White,
        Font = _fBold,
        TextAlign = ContentAlignment.MiddleCenter,
        Margin = new Padding(2, 0, 2, 2)
    };

    // ----- MONTH: traditional grid -----
    private void BuildMonthView()
    {
        var first = new DateTime(_calDate.Year, _calDate.Month, 1);
        DateTime gridStart = first.AddDays(-(int)first.DayOfWeek);
        int rows = MonthRows(first);
        var byDay = _calAppointments.GroupBy(a => a.AppointmentDate.Date).ToDictionary(g => g.Key, g => g.ToList());

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 7, RowCount = rows + 1, BackColor = JobsHeaderBack };
        for (int c = 0; c < 7; c++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        for (int r = 0; r < rows; r++) table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

        string[] names = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
        for (int c = 0; c < 7; c++) table.Controls.Add(DayHeader(names[c]), c, 0);

        int cellW = (_calBody.ClientSize.Width - _calBody.Padding.Horizontal) / 7 - 6;
        int cellH = (_calBody.ClientSize.Height - _calBody.Padding.Vertical - 30) / rows - 6;

        for (int i = 0; i < rows * 7; i++)
        {
            DateTime day = gridStart.AddDays(i);
            byDay.TryGetValue(day, out var items);
            table.Controls.Add(MonthCell(day, day.Month == first.Month, items ?? new List<Appointment>(), cellW, cellH),
                               i % 7, 1 + i / 7);
        }
        _calBody.Controls.Add(table);
    }

    private Panel MonthCell(DateTime day, bool inMonth, List<Appointment> items, int cellWidth, int cellHeight)
    {
        bool isToday = day.Date == DateTime.Today;
        Color back = !inMonth ? Color.FromArgb(238, 238, 238)
                   : isToday ? CalTodayBack
                   : items.Count >= 3 ? Color.FromArgb(200, 218, 243)       // several jobs: stronger shade
                   : items.Count > 0 ? Color.FromArgb(230, 239, 250)        // at least one job
                   : Color.White;

        var cell = new Panel { Dock = DockStyle.Fill, BackColor = back, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(1), Cursor = Cursors.Hand };
        EventHandler openDay = (s, e) => GoToDay(day);
        cell.Click += openDay;

        var number = new Label
        {
            Text = day.Day.ToString(),
            AutoSize = true,
            Left = 4,
            Top = 3,
            Font = _fBold,
            Cursor = Cursors.Hand,
            ForeColor = !inMonth ? Color.Gray : isToday ? JobsHeaderBlue : Color.Black,
            BackColor = Color.Transparent
        };
        number.Click += openDay;

        if (items.Count > 0)
        {
            var badge = new Label
            {
                Text = items.Count == 1 ? "1 job" : $"{items.Count} jobs",
                AutoSize = true,
                Font = _fSmallBold,
                ForeColor = Color.White,
                Padding = new Padding(4, 1, 4, 1),
                Top = 3,
                Cursor = Cursors.Hand,
                BackColor = items.Count >= 3 ? Color.FromArgb(190, 90, 20) : JobsHeaderBlue
            };
            badge.Click += openDay;
            cell.Controls.Add(badge);
            cell.Resize += (s, e) => badge.Left = cell.ClientSize.Width - badge.Width - 4;
        }

        int maxLines = Math.Max(1, (cellHeight - 28) / 19);
        bool more = items.Count > maxLines;
        int showCount = more ? Math.Max(0, maxLines - 1) : items.Count;

        int y = 26;
        foreach (var a in items.Take(showCount))
        {
            Job job = a.Job;
            var line = new Label
            {
                Text = $"{ClockText(a.StartTime)} {job.Customer.CustomerName}",
                AutoSize = false,
                AutoEllipsis = true,
                Left = 4,
                Top = y,
                Width = Math.Max(40, cellWidth - 12),
                Height = 17,
                Font = _fSmall,
                BackColor = Tint(StatusAccent(job.JobStatus), 0.7),
                ForeColor = Color.Black,
                UseMnemonic = false,
                Padding = new Padding(3, 1, 0, 0),
                Cursor = Cursors.Hand
            };
            line.Click += (s, e) => ShowJobDetails(job);
            cell.Controls.Add(line);
            y += 19;
        }
        if (more)
        {
            var rest = new Label
            {
                Text = $"+{items.Count - showCount} more",
                AutoSize = true,
                Left = 4,
                Top = y,
                Font = _fSmall,
                ForeColor = JobsHeaderBlue,
                Cursor = Cursors.Hand
            };
            rest.Click += openDay;
            cell.Controls.Add(rest);
        }

        cell.Controls.Add(number);
        return cell;
    }

    // ----- DAY: the selected day's appointments in time order -----
    private void BuildDayView()
    {
        DateTime day = _calDate.Date;
        var items = _calAppointments.Where(a => a.AppointmentDate.Date == day)
                                    .OrderBy(a => a.StartTime).ThenBy(a => a.EndTime).ToList();

        var list = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(8)
        };

        if (items.Count == 0)
            list.Controls.Add(new Label
            {
                Text = "No appointments scheduled for this day.",
                AutoSize = false,
                Height = 50,
                Font = _fNormal,
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleCenter
            });
        else
        {
            int overlapping = items.Count(a => items.Any(o => o != a && Overlaps(a, o)));
            string summary = items.Count == 1 ? "1 appointment" : $"{items.Count} appointments";
            if (overlapping > 0) summary += $"  -  {overlapping} of them overlap in time";
            list.Controls.Add(new Label { Text = summary, AutoSize = false, Height = 28, Font = _fBold, TextAlign = ContentAlignment.MiddleLeft });

            foreach (var a in items) list.Controls.Add(EventCard(a, DayEventText(a, items)));
        }

        list.SizeChanged += (s, e) => ResizeEvents(list);
        _calBody.Controls.Add(list);
    }

    private static bool Overlaps(Appointment a, Appointment b) => a.StartTime < b.EndTime && b.StartTime < a.EndTime;

    // ----- the appointment "cards" used by the week and day views -----
    // a colored bar on the left (strong status color) and a tinted body; clicking opens the job details
    private Panel EventCard(Appointment a, string text)
    {
        Job job = a.Job;
        Color accent = StatusAccent(job.JobStatus);

        var label = new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            BackColor = Tint(accent, 0.8),
            ForeColor = Color.Black,
            Font = _fSmall,
            Padding = new Padding(5, 3, 3, 3),
            UseMnemonic = false,
            Cursor = Cursors.Hand
        };
        var host = new Panel
        {
            BackColor = accent,
            Padding = new Padding(4, 0, 0, 0),
            Margin = new Padding(0, 0, 0, 4),
            Cursor = Cursors.Hand,
            Tag = a
        };
        host.Controls.Add(label);

        EventHandler open = (s, e) => ShowJobDetails(job);
        host.Click += open;
        label.Click += open;
        return host;
    }

    private static void ResizeEvents(FlowLayoutPanel panel)
    {
        int w = Math.Max(60, panel.ClientSize.Width - panel.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);
        foreach (Control c in panel.Controls)
        {
            if (c is Panel host && host.Tag is Appointment) SizeEventCard(host, w);
            else c.Width = w;
        }
    }

    private static void SizeEventCard(Panel host, int width)
    {
        var label = host.Controls.OfType<Label>().First();
        int textWidth = Math.Max(20, width - host.Padding.Horizontal - label.Padding.Horizontal);
        Size size = TextRenderer.MeasureText(label.Text, label.Font, new Size(textWidth, int.MaxValue),
                                             TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        host.Width = width;
        host.Height = size.Height + label.Padding.Vertical + 2;
    }

    private static string ClockText(TimeSpan t) =>
        DateTime.Today.Add(t).ToString("h:mm tt", CultureInfo.InvariantCulture);

    private static string DisplayName(Job j) =>
        string.IsNullOrWhiteSpace(j.CompanyName) ? j.Customer.CustomerName : $"{j.Customer.CustomerName} ({j.CompanyName})";

    private static string WeekEventText(Appointment a)
    {
        Job j = a.Job;
        string text = $"{ClockText(a.StartTime)} - {ClockText(a.EndTime)}{Environment.NewLine}{DisplayName(j)}{Environment.NewLine}{j.JobDescription}";
        if (j.AssignedTech != null) text += Environment.NewLine + "Tech: " + j.AssignedTech.FullName;
        return text;
    }

    private static string DayEventText(Appointment a, List<Appointment> all)
    {
        Job j = a.Job;
        var sb = new StringBuilder();
        sb.AppendLine($"{ClockText(a.StartTime)} - {ClockText(a.EndTime)}     |     {StatusText(j.JobStatus)}");
        sb.AppendLine(DisplayName(j));
        sb.AppendLine($"{j.JobDescription}     |     Tech: {j.AssignedTech?.FullName ?? "Unassigned"}");
        sb.AppendLine($"{j.Customer.PhoneNumber}     |     {j.Customer.GetFullAddress()}");

        var others = all.Where(o => o != a && Overlaps(a, o)).ToList();
        if (others.Count > 0)
            sb.Append("OVERLAPS WITH: " + string.Join("; ", others.Select(o =>
                $"{o.Job.Customer.CustomerName} ({ClockText(o.StartTime)} - {ClockText(o.EndTime)})")));

        return sb.ToString().TrimEnd();
    }

    // ================================================================
    //  JOB DETAILS (opened from the calendar) with the Edit Job button
    // ================================================================
    private void ShowJobDetails(Job job)
    {
        Color accent = StatusAccent(job.JobStatus);
        using var textFont = new Font(Font.FontFamily, 10F);
        using var dlg = new Form
        {
            Text = $"Job #{job.JobId}",
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            ClientSize = new Size(540, 390),
            Font = Font
        };

        var bar = new Label
        {
            Dock = DockStyle.Top,
            Height = 34,
            BackColor = accent,
            ForeColor = Color.White,
            Font = _fBold,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0),
            Text = $"Job #{job.JobId}  -  {StatusText(job.JobStatus)}"
        };

        var box = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            Font = textFont,
            TabStop = false,
            Left = 14,
            Top = 46,
            Width = 512,
            Height = 290,
            Text = BuildMessageText(job) + Environment.NewLine +
                   $"Status:\t{StatusText(job.JobStatus)}" + Environment.NewLine +
                   $"Technician:\t{job.AssignedTech?.FullName ?? "Unassigned"}"
        };
        box.HandleCreated += (s, e) => SendMessage(box.Handle, EM_SETTABSTOPS, (IntPtr)1, new[] { 60 });

        var edit = new Button
        {
            Text = "Edit Job",
            Left = 318,
            Top = 346,
            Width = 100,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            BackColor = accent,
            ForeColor = Color.White,
            Font = _fBold,
            DialogResult = DialogResult.OK
        };
        edit.FlatAppearance.BorderSize = 0;
        var close = new Button { Text = "Close", Left = 426, Top = 346, Width = 100, Height = 34, DialogResult = DialogResult.Cancel };

        dlg.Controls.AddRange(new Control[] { box, bar, edit, close });
        dlg.AcceptButton = edit;
        dlg.CancelButton = close;

        if (dlg.ShowDialog(this) == DialogResult.OK) EditJobFromMessages(job.JobId);     // Add Job tab, "Update Job" mode
    }

    // ================================================================
    //  STATUS TEXT AND COLORS (one place, used by the list, the calendar and the details)
    // ================================================================
    // these are the real JobStatus values; to show different words on screen, change them here only,
    // for example: JobStatus.Scheduled => "Accepted", JobStatus.Completed => "Closed"
    private static string StatusText(JobStatus status) => status switch
    {
        JobStatus.InProgress => "In Progress",
        _ => status.ToString()
    };

    private static Color StatusAccent(JobStatus status) => status switch         
    {
        JobStatus.Pending => Color.FromArgb(222, 150, 0),       // amber
        JobStatus.Scheduled => Color.FromArgb(52, 120, 200),    // blue=
        JobStatus.InProgress => Color.FromArgb(225, 105, 30),   // orange
        JobStatus.Closed => Color.FromArgb(40, 150, 80),     // green
        JobStatus.Cancelled => Color.FromArgb(200, 55, 55),     // red
        _ => Color.Gray
    };

    // a lighter version of a color (amount 0 = same color, 1 = white)
    private static Color Tint(Color c, double amount) => Color.FromArgb(
        (int)(c.R + (255 - c.R) * amount), (int)(c.G + (255 - c.G) * amount), (int)(c.B + (255 - c.B) * amount));
}


