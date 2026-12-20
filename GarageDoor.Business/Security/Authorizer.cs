using GarageDoor.Business.Interfaces;
using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Security
{
    public class Authorizer
    {
        public static readonly Role[] Staff = { Role.Admin, Role.Agent };
        public static readonly Role[] AdminOnly = { Role.Admin };

        private readonly IUserRepository _users;

        public Authorizer(IUserRepository users) => _users = Guard.NotNull(users, nameof(users));

        // returns the acting user, or throws if they don't exist, are inactive, or have the wrong role;
        // with no roles given, any active user is allowed
        public User Require(int userId, params Role[] allowedRoles)
        {
            User user = _users.GetById(userId) ?? throw new KeyNotFoundException($"User {userId} was not found.");
            if (user.AccountStatus != AccountStatus.Active)
                throw new UnauthorizedAccessException("This account is not active.");
            if (allowedRoles.Length > 0 && !allowedRoles.Contains(user.Role))
                throw new UnauthorizedAccessException("Your role is not allowed to do this.");
            return user;
        }
    }
}
