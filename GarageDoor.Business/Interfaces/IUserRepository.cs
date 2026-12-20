using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Interfaces
{
    public interface IUserRepository
    {
        User? GetById(int userId);
        User? GetByUsername(string username);
        IReadOnlyList<User> GetAll();
        IReadOnlyList<User> GetByRole(Role role);
        bool UsernameExists(string username);
        void Add(User user);
        void Update(User user);
    }
}
