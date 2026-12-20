using GarageDoor.Business.Interfaces;
using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using GarageDoor.Data.Helper;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Data.DbContext
{
    public class UserMySQLContext : IUserRepository
    {
        private readonly DbSession _db;

        public UserMySQLContext(DbSession db) => _db = Guard.NotNull(db, nameof(db));

        public User? GetById(int userId) => _db.Users.FirstOrDefault(u => u.UserId == userId);

        public User? GetByUsername(string username) => _db.Users.FirstOrDefault(u =>
            string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));

        public IReadOnlyList<User> GetAll() => _db.Users.ToList();

        public IReadOnlyList<User> GetByRole(Role role) => _db.Users.Where(u => u.Role == role).ToList();

        public bool UsernameExists(string username) => GetByUsername(username) is not null;

        public void Add(User user) => _db.SaveUser(user);

        public void Update(User user) => _db.SaveUser(user);
    }
}
