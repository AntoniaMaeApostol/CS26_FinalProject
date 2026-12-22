using System;
using System.Windows.Forms;
using MySqlConnector;

namespace Garage_Door_Services
{
    public partial class AdminorAgentForm
    {
        // Call once, right after InitializeComponent()
        private void InitTechReport()
        {
            btnReport_Search.Click += (s, e) => ShowTechReport();
            txtSerachTechnician.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                ShowTechReport();
            };

            // Reload when the tab is opened, so new jobs appear
            tabMain.SelectedIndexChanged += (s, e) =>
            {
                if (tabMain.SelectedTab == tabReports) ShowTechReport();
            };
            tabReports_ControlTabs.SelectedIndexChanged += (s, e) => ShowTechReport();

            ShowTechReport();
        }

        private void ShowTechReport()
        {
            // Total and Avg. Ticket count closed jobs only
            const string sql = @"
SELECT u.fullName,
  COUNT(j.jobID) AS totalJobs,
  COALESCE(SUM(j.jobStatus = 'Closed'), 0) AS closed,
  COALESCE(SUM(j.jobStatus LIKE 'Cancel%'), 0) AS canceled,
  COALESCE(SUM(CASE WHEN j.jobStatus = 'Closed'
      THEN b.laborCost + b.partsCost + b.additionalCharges ELSE 0 END), 0) AS total
FROM tblusers u
LEFT JOIN tbljobs j ON j.assignedTechID = u.userID
LEFT JOIN tbljobbilling b ON b.jobID = j.jobID
WHERE u.userRole = 'Technician' AND u.fullName LIKE @search
GROUP BY u.userID, u.fullName
ORDER BY u.fullName;";

            using var con = AppServices.Database.OpenConnection();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@search", "%" + txtSerachTechnician.Text.Trim() + "%");
            using var r = cmd.ExecuteReader();

            dgvTechnicians.Rows.Clear();
            while (r.Read())
            {
                int totalJobs = Convert.ToInt32(r["totalJobs"]);
                int closed = Convert.ToInt32(r["closed"]);
                int canceled = Convert.ToInt32(r["canceled"]);
                decimal total = Convert.ToDecimal(r["total"]);
                decimal closedPct = totalJobs == 0 ? 0 : closed * 100m / totalJobs;
                decimal average = closed == 0 ? 0 : total / closed;

                dgvTechnicians.Rows.Add(r.GetString("fullName"), closedPct.ToString("0") + "%",
                    totalJobs, closed, canceled, "$" + average.ToString("0.00"),
                    "$" + total.ToString("0.00"));
            }
            dgvTechnicians.ClearSelection();
        }
    }
}
