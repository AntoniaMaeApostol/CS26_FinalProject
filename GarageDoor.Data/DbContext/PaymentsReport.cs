using System;
using System.Collections.Generic;
using System.Linq;
using GarageDoor.Data.Connections;
using MySqlConnector;

namespace GarageDoor.Data
{
    public class TechnicianSummary
    {
        public int TechnicianId { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public int Jobs { get; set; }
    }

    public class PaymentRow
    {
        public int JobId { get; set; }
        public DateTime Date { get; set; }
        public string Address { get; set; } = "";
        public decimal Percent { get; set; }
        public decimal Total { get; set; }
        public decimal Parts { get; set; }
        public decimal Cash { get; set; }
        public decimal Credit { get; set; }
        public decimal Check { get; set; }
        public bool Settled { get; set; }
        public decimal Profit => Math.Round((Total - Parts) * Percent / 100m, 2);
        // Assumption: matches the all-cash rows in the reference screen.
        public decimal Balance => Profit;
    }

    public class PaymentsReportRepository
    {
        private readonly DatabaseConnection _db;
        public PaymentsReportRepository(DatabaseConnection database) => _db = database;

        private MySqlConnection Open() => _db.OpenConnection();

        public List<TechnicianSummary> GetTechnicians(DateTime from, DateTime to, string search = "")
        {
            const string sql = @"
SELECT u.userID, u.fullName, u.phoneNum, u.email, COUNT(j.jobID) AS jobs
FROM tblusers u
LEFT JOIN tbljobs j ON j.assignedTechID = u.userID
     AND j.jobDate BETWEEN @from AND @to AND j.jobStatus <> 'Cancelled'
WHERE u.userRole = 'Technician'
  AND (@search = '' OR u.fullName LIKE @like OR j.companyName LIKE @like)
GROUP BY u.userID, u.fullName, u.phoneNum, u.email
ORDER BY u.fullName;";
            using var con = Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@from", from.Date);
            cmd.Parameters.AddWithValue("@to", to.Date);
            cmd.Parameters.AddWithValue("@search", search.Trim());
            cmd.Parameters.AddWithValue("@like", "%" + search.Trim() + "%");
            var list = new List<TechnicianSummary>();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new TechnicianSummary
                {
                    TechnicianId = r.GetInt32("userID"),
                    Name = r.GetString("fullName"),
                    Phone = r.GetString("phoneNum"),
                    Email = r.GetString("email"),
                    Jobs = Convert.ToInt32(r["jobs"])
                });
            return list;
        }

        public List<PaymentRow> GetJobs(int technicianId, DateTime from, DateTime to)
        {
            const string sql = @"
SELECT j.jobID, j.jobDate, c.address, u.commissionPercent, j.isSettled,
  COALESCE(b.laborCost + b.partsCost + b.additionalCharges, 0) AS total,
  COALESCE(b.partsCost, 0) AS parts,
  COALESCE(p.cash, 0) AS cash, COALESCE(p.credit, 0) AS credit, COALESCE(p.chk, 0) AS chk
FROM tbljobs j
JOIN tblcustomers c ON c.customerID = j.customerID
JOIN tblusers u ON u.userID = j.assignedTechID
LEFT JOIN tbljobbilling b ON b.jobID = j.jobID
LEFT JOIN (
  SELECT jobID,
    SUM(CASE WHEN paymentMethod LIKE '%cash%' THEN amountPaid ELSE 0 END) AS cash,
    SUM(CASE WHEN paymentMethod LIKE '%credit%' THEN amountPaid ELSE 0 END) AS credit,
    SUM(CASE WHEN paymentMethod LIKE '%che%' THEN amountPaid ELSE 0 END) AS chk
  FROM tblpayments GROUP BY jobID
) p ON p.jobID = j.jobID
WHERE j.assignedTechID = @tech AND j.jobDate BETWEEN @from AND @to
  AND j.jobStatus <> 'Cancelled'
ORDER BY j.jobDate DESC;";
            using var con = Open();
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@tech", technicianId);
            cmd.Parameters.AddWithValue("@from", from.Date);
            cmd.Parameters.AddWithValue("@to", to.Date);
            var list = new List<PaymentRow>();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new PaymentRow
                {
                    JobId = r.GetInt32("jobID"),
                    Date = r.GetDateTime("jobDate"),
                    Address = r.GetString("address"),
                    Percent = r.GetDecimal("commissionPercent"),
                    Total = r.GetDecimal("total"),
                    Parts = r.GetDecimal("parts"),
                    Cash = r.GetDecimal("cash"),
                    Credit = r.GetDecimal("credit"),
                    Check = r.GetDecimal("chk"),
                    Settled = Convert.ToBoolean(r["isSettled"])
                });
            return list;
        }

        // Settle/Unsettle Selected: pass the checked IDs.
        // Settle/Unsettle All: pass GetJobs(...).Select(x => x.JobId).
        public int SetSettled(IEnumerable<int> jobIds, bool settled, int userId)
        {
            var ids = jobIds.Distinct().ToList();
            if (ids.Count == 0) return 0;
            var names = ids.Select((_, i) => "@id" + i).ToList();
            using var con = Open();
            using var cmd = new MySqlCommand(
                "UPDATE tbljobs SET isSettled=@s, settledAt=IF(@s, NOW(), NULL), " +
                "settledByID=IF(@s, @user, NULL) WHERE isSettled<>@s AND jobID IN (" +
                string.Join(",", names) + ")", con);
            cmd.Parameters.AddWithValue("@s", settled ? 1 : 0);
            cmd.Parameters.AddWithValue("@user", userId);
            for (int i = 0; i < ids.Count; i++) cmd.Parameters.AddWithValue(names[i], ids[i]);
            return cmd.ExecuteNonQuery();
        }
    }
}