using GarageDoor.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class Admin : User
    {
        public int AdminId => UserId;
        public override Role Role => Role.Admin;

        public Admin() { }

        public Admin(string fullname, string email, string phoneNum, string username, string passwordHash)
            : base(fullname, email, phoneNum, username, passwordHash) { }

        public override string GetDashboardName() => "Admin Dashboard";




    }
}

