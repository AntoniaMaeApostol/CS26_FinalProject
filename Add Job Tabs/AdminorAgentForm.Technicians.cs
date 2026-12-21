using System;
using System.Collections.Generic;
using System.Text;
using GarageDoor.Domain.Enums;

namespace Garage_Door_Services 
{
    public partial class AdminorAgentForm
    {
        private void btnSettings_Technician_Add_Click(object sender, EventArgs e)
        {
            using (AddTechnicianForm form = new AddTechnicianForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadTechnicians();
                }
            }
        }
           private void LoadTechnicians()
        {
            var technicians = AppServices.Users.GetUsersByRole(
                AppServices.Me,
                Role.Technician
            );

            tlpTechnicians.SuspendLayout();

            try
            {
                tlpTechnicians.Controls.Clear();
                tlpTechnicians.RowStyles.Clear();
                tlpTechnicians.ColumnStyles.Clear();

                tlpTechnicians.ColumnCount = 4;
                tlpTechnicians.RowCount = technicians.Count + 1;

                // Column widths
                tlpTechnicians.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 28F));

                tlpTechnicians.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 22F));

                tlpTechnicians.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 20F));

                tlpTechnicians.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 30F));

                // Fixed row heights
                for (int row = 0; row <= technicians.Count; row++)
                {
                    tlpTechnicians.RowStyles.Add(
                        new RowStyle(SizeType.Absolute, 40F));
                }

                // Headers
                string[] headers =
                {
            "Technician",
            "Location",
            "Phone",
            "Email"
        };

                for (int col = 0; col < headers.Length; col++)
                {
                    tlpTechnicians.Controls.Add(
                        CreateCell(headers[col], true),
                        col,
                        0);
                }

                // Technician information
                int rowIndex = 1;

                foreach (var tech in technicians)
                {
                    string[] values =
                    {
                tech.FullName,
                "", // Location: connect after adding it to your model/database
                tech.PhoneNum,
                tech.Email
            };

                    for (int col = 0; col < values.Length; col++)
                    {
                        tlpTechnicians.Controls.Add(
                            CreateCell(values[col], false),
                            col,
                            rowIndex);
                    }

                    rowIndex++;
                }
            }
            finally
            {
                tlpTechnicians.ResumeLayout(true);
            }
        }

    }
}
