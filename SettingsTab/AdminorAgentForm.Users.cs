using System;
using System.Collections.Generic;
using System.Text;

namespace Garage_Door_Services 
{
    public partial class AdminorAgentForm
    {
        private void btnSettings_Users_Add_Click(object sender, EventArgs e)
        {
            using (AddUserForm addUserForm = new AddUserForm())
            {
                if (addUserForm.ShowDialog() == DialogResult.OK)
                {
                    // Refresh the user list after adding a new user
                    LoadUsers();
                }
            }
        }

        private void LoadUsers()
        {
            var users = AppServices.Users.GetAllUsers(AppServices.Me);

            tlpUsers.SuspendLayout();

            try
            {
                tlpUsers.Controls.Clear();
                tlpUsers.RowStyles.Clear();
                tlpUsers.ColumnStyles.Clear();

                tlpUsers.ColumnCount = 6;
                tlpUsers.RowCount = users.Count + 1;

                // Six equal columns
                for (int col = 0; col < 6; col++)
                {
                    tlpUsers.ColumnStyles.Add(
                        new ColumnStyle(SizeType.Percent, 16.6667F));
                }

                // Fixed height for every row
                for (int row = 0; row <= users.Count; row++)
                {
                    tlpUsers.RowStyles.Add(
                        new RowStyle(SizeType.Absolute, 40F));
                }

                // Headers
                string[] headers =
                {
            "Name",
            "Username",
            "Email",
            "Role",
            "Status",
            "Created When"
        };

                for (int col = 0; col < headers.Length; col++)
                {
                    tlpUsers.Controls.Add(
                        CreateCell(headers[col], true), col, 0);
                }

                // User records
                int rowIndex = 1;

                foreach (var user in users)
                {
                    string[] values =
                    {
                user.FullName,
                user.Username,
                user.Email,
                user.Role.ToString(),
                user.AccountStatus.ToString(),
                user.CreatedAt.ToString("MMM dd, yyyy hh:mm tt")
            };

                    for (int col = 0; col < values.Length; col++)
                    {
                        tlpUsers.Controls.Add(
                            CreateCell(values[col], false), col, rowIndex);
                    }

                    rowIndex++;
                }
            }
            finally
            {
                tlpUsers.ResumeLayout(true);
            }
        }
        private Label CreateCell(string value, bool isHeader)
        {
            return new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 4, 0),

                BackColor = isHeader
                    ? Color.SteelBlue
                    : Color.White,

                ForeColor = isHeader
                    ? Color.White
                    : Color.Black,

                Font = new Font(
                    "Segoe UI",
                    9F,
                    isHeader ? FontStyle.Bold : FontStyle.Regular
                ),

                BorderStyle = BorderStyle.FixedSingle
            };
        }
    }
}
