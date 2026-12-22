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

                tlpTechnicians.ColumnCount = 5;
                tlpTechnicians.RowCount = technicians.Count + 1;

                tlpTechnicians.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                tlpTechnicians.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
                tlpTechnicians.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
                tlpTechnicians.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                tlpTechnicians.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));

                for (int row = 0; row <= technicians.Count; row++)
                {
                    tlpTechnicians.RowStyles.Add(
                        new RowStyle(SizeType.Absolute, 40F));
                }

                string[] headers =
                {
            "Technician",
            "Location",
            "Phone",
            "Email",
            "Action"
        };

                for (int col = 0; col < headers.Length; col++)
                {
                    tlpTechnicians.Controls.Add(
                        CreateCell(headers[col], true),
                        col,
                        0
                    );
                }

                int rowIndex = 1;

                foreach (var tech in technicians)
                {
                    string[] values =
                    {
                tech.FullName,
                "",
                tech.PhoneNum,
                tech.Email
            };

                    for (int col = 0; col < values.Length; col++)
                    {
                        tlpTechnicians.Controls.Add(
                            CreateCell(values[col], false),
                            col,
                            rowIndex
                        );
                    }

                    Button btnRemove = new Button
                    {
                        Text = "Remove",
                        Name = $"btnRemoveTech_{tech.UserId}",
                        Width = 75,
                        Height = 28,
                        BackColor = Color.Firebrick,
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand,
                        Tag = tech.UserId
                    };

                    btnRemove.FlatAppearance.BorderSize = 0;

                    btnRemove.Click += BtnRemoveTechnician_Click;

                    tlpTechnicians.Controls.Add(
                        btnRemove,
                        4,
                        rowIndex
                    );

                    rowIndex++;
                }
            }
            finally
            {
                tlpTechnicians.ResumeLayout(true);
            }
        }

        private void BtnRemoveTechnician_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not int technicianId)
                return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this technician?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            // Removal logic will go here after connecting it
            // to your existing UserManager and repository.

            MessageBox.Show(
                "The removal method has not been connected yet.",
                "Notice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

    }
}
