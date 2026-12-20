using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public abstract class User
    {
        public const int MinPasswordLength = 8;

        public int UserId {  get; set; }//assigned in db
        public string FullName { get;  set; } = string.Empty;
        public string Email { get;  set; } = string.Empty;
        public string PhoneNum { get;  set; } = string.Empty;
        public string Username { get;  set; } = string.Empty;
        public string PasswordHash { get;  set; } = string.Empty;
        public AccountStatus AccountStatus { get;  set; } = AccountStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsLoggedIn { get; private set; }

        public abstract Role Role { get; }
        public abstract string GetDashboardName();

        protected User() { }

        protected User(string fullName, string email, string phoneNum, string username, string passwordHash)
        {
            UpdateProfile(fullName, email, phoneNum);
            Username = Guard.NotEmpty(username, nameof(username));
            PasswordHash = Guard.NotEmpty(passwordHash, nameof(passwordHash));
        }

        public static void ValidatePassword(string? password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < MinPasswordLength)
                throw new ArgumentException($"Password must be at least {MinPasswordLength} characters.");
        }

        public bool Login(string password, IPasswordHasher hasher)
        {
            Guard.NotNull(hasher, nameof(hasher));
            if (AccountStatus != AccountStatus.Active) return false;
            IsLoggedIn = hasher.Verify(password ?? string.Empty, PasswordHash);
            return IsLoggedIn;
        }

        public void Logout() => IsLoggedIn = false;

        public void UpdateProfile(string fullName, string email, string phoneNum)
        {
            FullName = Guard.NotEmpty(fullName, nameof(fullName));
            PhoneNum = Guard.NotEmpty(phoneNum, nameof(phoneNum));
            email = (email ?? string.Empty).Trim();
            if (email.Length > 0 && !email.Contains('@'))
                throw new ArgumentException("Email is not valid.", nameof(email));
            Email = email;
        }

        public void ChangePassword(string currentPassword, string newPassword, IPasswordHasher hasher)
        {
            Guard.NotNull(hasher, nameof(hasher));
            if (!hasher.Verify(currentPassword ?? string.Empty, PasswordHash))
                throw new InvalidOperationException("The current password is incorrect.");
            SetPassword(newPassword, hasher);
        }

        // the manager only calls this after checking that an admin is asking
        public void ResetPassword(string newPassword, IPasswordHasher hasher) =>
            SetPassword(newPassword, Guard.NotNull(hasher, nameof(hasher)));

        public void Activate() => SetStatus(AccountStatus.Active);
        public void Deactivate() => SetStatus(AccountStatus.Inactive);
        public void Suspend() => SetStatus(AccountStatus.Suspended);

        public string ViewProfile() => $"{FullName} ({Role}) | {Email} | {PhoneNum}";

        private void SetPassword(string newPassword, IPasswordHasher hasher)
        {
            ValidatePassword(newPassword);
            PasswordHash = hasher.Hash(newPassword);
        }

        private void SetStatus(AccountStatus status)
        {
            AccountStatus = status;
            if (status != AccountStatus.Active) IsLoggedIn = false;
        }

    }
}
