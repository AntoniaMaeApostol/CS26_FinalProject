using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GarageDoor.Data;

namespace Garage_Door_Services
{
    public partial class AdminorAgentForm
    {
        private bool sendingEmail;

        private async Task EmailTechnicians(List<TechnicianSummary> techs)
        {
            if (sendingEmail) return;

            var from = Environment.GetEnvironmentVariable("GARAGE_GMAIL");
            var password = Environment.GetEnvironmentVariable("GARAGE_GMAIL_PASSWORD");
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Set GARAGE_GMAIL and GARAGE_GMAIL_PASSWORD, then restart Visual Studio.");
                return;
            }

            var targets = techs.Where(t => t.Jobs > 0 && !string.IsNullOrWhiteSpace(t.Email)).ToList();
            if (targets.Count == 0)
            {
                MessageBox.Show("No technician with jobs and an email address.");
                return;
            }

            var list = string.Join("\n", targets.Select(t => $"{t.Name} <{t.Email}>"));
            if (MessageBox.Show("Send payment reports to:\n\n" + list, "Send email",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            sendingEmail = true;
            int sent = 0;
            var failed = new List<string>();
            try
            {
                using var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(from, password.Replace(" ", ""))
                };
                foreach (var t in targets)
                {
                    try
                    {
                        var jobs = paymentsRepo.GetJobs(t.TechnicianId, FirstDate, LastDate);
                        using var mail = new MailMessage(from, t.Email)
                        {
                            Subject = "Your payment report - Garage Door Services",
                            Body = BuildReport(t.Name, jobs),
                            IsBodyHtml = true
                        };
                        await smtp.SendMailAsync(mail);
                        sent++;
                    }
                    catch (Exception ex)
                    {
                        failed.Add($"{t.Name}: {ex.Message}");
                    }
                }
            }
            finally
            {
                sendingEmail = false;
            }

            MessageBox.Show($"Sent: {sent}" +
                (failed.Count > 0 ? "\nFailed:\n" + string.Join("\n", failed) : ""));
        }

        private static string BuildReport(string name, List<PaymentRow> jobs)
        {
            var html = new StringBuilder();
            html.Append($"<p>Hi {WebUtility.HtmlEncode(name)},</p><p>Here is your payment report.</p>");
            html.Append("<table border='1' cellpadding='5' style='border-collapse:collapse'>");
            html.Append("<tr><th>Job</th><th>Date</th><th>Address</th><th>Total</th>" +
                        "<th>Parts</th><th>Profit</th><th>Balance</th><th>Status</th></tr>");
            foreach (var j in jobs)
                html.Append($"<tr><td>{j.JobId}</td><td>{j.Date:MM/dd/yyyy}</td>" +
                    $"<td>{WebUtility.HtmlEncode(j.Address)}</td><td>{Money(j.Total)}</td>" +
                    $"<td>{Money(j.Parts)}</td><td>{Money(j.Profit)}</td><td>{Money(j.Balance)}</td>" +
                    $"<td>{(j.Settled ? "Settled" : "Not settled")}</td></tr>");
            html.Append($"<tr><th colspan='3'>Totals</th><th>{Money(jobs.Sum(j => j.Total))}</th>" +
                $"<th>{Money(jobs.Sum(j => j.Parts))}</th><th>{Money(jobs.Sum(j => j.Profit))}</th>" +
                $"<th>{Money(jobs.Sum(j => j.Balance))}</th><th></th></tr></table>");
            return html.ToString();
        }
    }
}
