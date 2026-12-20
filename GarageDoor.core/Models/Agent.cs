using GarageDoor.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class Agent : User
    {
        public int AgentId => UserId;
        public override Role Role => Role.Agent;

        public Agent() { }

        public Agent(string fullName, string email, string phoneNum, string username, string passwordHash)
            : base(fullName, email, phoneNum, username, passwordHash) { }

        public override string GetDashboardName() => "Dispatch Dashboard";
    }
}
