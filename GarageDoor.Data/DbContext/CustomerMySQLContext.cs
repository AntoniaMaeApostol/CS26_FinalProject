using GarageDoor.Business.Interfaces;
using GarageDoor.Data.Helper;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Data.DbContext
{
    public class CustomerMySQLContext : ICustomerRepository
    {
        private readonly DbSession _db;

        public CustomerMySQLContext(DbSession db) => _db = Guard.NotNull(db, nameof(db));

        public Customer? GetById(int customerId) => _db.Customers.FirstOrDefault(c => c.CustomerId == customerId);

        public IReadOnlyList<Customer> GetAll() => _db.Customers.OrderBy(c => c.CustomerName).ToList();

        public IReadOnlyList<Customer> Search(string term)
        {
            term = (term ?? string.Empty).Trim();
            if (term.Length == 0) return GetAll();
            return _db.Customers.Where(c => Has(c.CustomerName, term) || Has(c.PhoneNumber, term) ||
                                            Has(c.Phone2, term) || Has(c.Email, term))
                                .OrderBy(c => c.CustomerName).ToList();
        }

        public void Add(Customer customer) => _db.SaveCustomer(customer);

        public void Update(Customer customer) => _db.SaveCustomer(customer);

        public void Remove(Customer customer) => _db.DeleteCustomer(customer);

        private static bool Has(string value, string term) => value.Contains(term, StringComparison.OrdinalIgnoreCase);
    }
}
