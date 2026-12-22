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

                // Table settings
                tlpTechnicians.AutoSize = false;
                tlpTechnicians.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
                tlpTechnicians.Dock = DockStyle.Top;
                tlpTechnicians.Anchor = AnchorStyles.Top |
                                        AnchorStyles.Left |
                                        AnchorStyles.Right;

                tlpTechnicians.ColumnCount = 5;
                tlpTechnicians.RowCount = technicians.Count + 1;

                // Fixed row height: 40 pixels
                const int rowHeight = 40;

                tlpTechnicians.Height = (technicians.Count + 1) * rowHeight;

                // Column widths
                float[] columnWidths = { 25F, 20F, 18F, 25F, 12F };

                foreach (float width in columnWidths)
                {
                    tlpTechnicians.ColumnStyles.Add(
                        new ColumnStyle(SizeType.Percent, width)
                    );
                }

                // Make ALL rows the same height
                for (int row = 0; row < tlpTechnicians.RowCount; row++)
                {
                    tlpTechnicians.RowStyles.Add(
                        new RowStyle(SizeType.Absolute, rowHeight)
                    );
                }

                // Headers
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

                // Technician records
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
                        Tag = tech.UserId,
                        Anchor = AnchorStyles.None,
                        Margin = new Padding(2)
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
                "Are you sure you want to remove this technician?\n\n" +
                "Their account will be deactivated, but their records will be preserved.",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                // Call your existing UserManager method
                AppServices.Users.DeactivateUser(
                    AppServices.Me,
                    technicianId
                );

                MessageBox.Show(
                    "Technician successfully removed.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Refresh technician table
                LoadTechnicians();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to remove technician.\n\n" + ex.Message,
                    "Removal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

            }

        }
    }
}
