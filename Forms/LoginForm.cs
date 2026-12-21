using Garage_Door_Services.Forms;
using GarageDoor.Data.Helper;
using GarageDoor.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Garage_Door_Services
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            var user = AppServices.Users.Login(txtUsername.Text, txtPassword.Text);   // null = wrong username or password
            if (user is null) { MessageBox.Show("Wrong username or password."); return; }

            AppServices.CurrentUser = user;

            Form dashboard = user.Role switch                                         // one dashboard per role
            {
                Role.Admin => new AdminorAgentForm(),
                Role.Agent => new AdminorAgentForm(),
                Role.Technician => new TechnicianForm(),
                _ => throw new InvalidOperationException($"No dashboard for role {user.Role}.")


            };

            txtPassword.Clear();
            Hide();
            dashboard.FormClosed += (s, args) =>                                      // back to login when closed
            {
                AppServices.Users.Logout(user.UserId);
                AppServices.CurrentUser = null;
                Show();
            };

            dashboard.FormClosed += (s, args) => Application.Exit();

            this.Hide();

            dashboard.Show();
        }
    }
}
