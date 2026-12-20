using GarageDoor.Business.Interfaces;
using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Managers
{
    public class UserManager
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher _hasher;

        public UserManager(IUserRepository repo, IPasswordHasher hasher)
        {
            _repo = Guard.NotNull(repo, nameof(repo));
            _hasher = Guard.NotNull(hasher, nameof(hasher));
        }

        // ---------- setup and authentication ----------

        public User? Login(string username, string password)
        {
            User? user = _repo.GetByUsername((username ?? string.Empty).Trim());
            if (user is null) return null;
            return user.Login(password, _hasher) ? user : null;
        }

        public void Logout(int userId) => GetRequired(userId).Logout();

        // ---------- admin-only management ----------
        public User CreateUser(int actingAdminId, Role role, string fullName, string email, string phoneNum,
                               string username, string password, string techColor = "#808080")
        {
            RequireAdmin(actingAdminId);
            return BuildAndSave(role, fullName, email, phoneNum, username, password, techColor);
        }

        public IReadOnlyList<User> GetAllUsers(int actingAdminId)
        {
            RequireAdmin(actingAdminId);
            return _repo.GetAll();
        }

        public IReadOnlyList<User> GetUsersByRole(int actingAdminId, Role role)
        {
            RequireAdmin(actingAdminId);
            return _repo.GetByRole(role);
        }

        public void ActivateUser(int actingAdminId, int userId)
        {
            RequireAdmin(actingAdminId);
            User user = GetRequired(userId);
            user.Activate();
            _repo.Update(user);
        }

        public void DeactivateUser(int actingAdminId, int userId)
        {
            RequireAdmin(actingAdminId);
            if (actingAdminId == userId)
                throw new InvalidOperationException("You cannot deactivate your own account.");
            User user = GetRequired(userId);
            user.Deactivate();
            _repo.Update(user);
        }

        public void ResetPassword(int actingAdminId, int userId, string newPassword)
        {
            RequireAdmin(actingAdminId);
            User user = GetRequired(userId);
            user.ResetPassword(newPassword, _hasher);
            _repo.Update(user);
        }

        // ---------- admin, or the user themselves ----------
        public void UpdateUser(int actingUserId, int userId, string fullName, string email, string phoneNum)
        {
            User acting = GetRequired(actingUserId);
            if (acting.Role != Role.Admin && acting.UserId != userId)
                throw new UnauthorizedAccessException("You can only edit your own profile.");

            User user = GetRequired(userId);
            user.UpdateProfile(fullName, email, phoneNum);
            _repo.Update(user);
        }

        // ---------- any signed-in user ----------
        public User GetUser(int userId) => GetRequired(userId);

        public IReadOnlyList<Technician> GetTechnicians() =>
            _repo.GetByRole(Role.Technician).OfType<Technician>().ToList();

        public void ChangePassword(int userId, string currentPassword, string newPassword)
        {
            User user = GetRequired(userId);
            user.ChangePassword(currentPassword, newPassword, _hasher);
            _repo.Update(user);
        }

        // ---------- helpers ----------
        private User BuildAndSave(Role role, string fullName, string email, string phoneNum,
                                  string username, string password, string techColor)
        {
            username = (username ?? string.Empty).Trim();
            if (username.Length == 0) throw new ArgumentException("Username is required.", nameof(username));
            if (_repo.UsernameExists(username))
                throw new InvalidOperationException($"The username '{username}' is already taken.");

            User.ValidatePassword(password);
            string hash = _hasher.Hash(password);

            User user = role switch
            {
                Role.Admin => new Admin(fullName, email, phoneNum, username, hash),
                Role.Agent => new Agent(fullName, email, phoneNum, username, hash),
                Role.Technician => new Technician(fullName, email, phoneNum, username, hash, techColor),
                _ => throw new ArgumentOutOfRangeException(nameof(role))
            };

            _repo.Add(user);
            return user;
        }

        private User GetRequired(int userId) =>
            _repo.GetById(userId) ?? throw new KeyNotFoundException($"User {userId} was not found.");

        private void RequireAdmin(int userId)
        {
            User user = GetRequired(userId);
            if (user.Role != Role.Admin || user.AccountStatus != AccountStatus.Active)
                throw new UnauthorizedAccessException("Only an active administrator can do this.");
        }

    }
}
