using System;
using System.Collections.Generic;
using System.Text;
using GarageDoor.Domain.Models;

namespace GarageDoor.Business.Interfaces
{
    public interface ICustomerRepository
    {
        Customer? GetById(int customerId);
        IReadOnlyList<Customer> GetAll();
        IReadOnlyList<Customer> Search(string term);
        void Add(Customer customer);
        void Update(Customer customer);
        void Remove(Customer customer);
    }
}
