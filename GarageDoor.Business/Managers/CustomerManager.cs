using GarageDoor.Business.Interfaces;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using System;
using GarageDoor.Business.Security;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Managers
{
    public class CustomerManager
    {
        private readonly ICustomerRepository _repo;
        private readonly Authorizer _auth;

        public CustomerManager(ICustomerRepository repo, Authorizer auth)
        {
            _repo = Guard.NotNull(repo, nameof(repo));
            _auth = Guard.NotNull(auth, nameof(auth));
        }

        public Customer AddCustomer(int actingUserId, string customerName, string phoneNumber, string address,
                                    string city, string state, string zipCode, string country = "",
                                    string email = "", string phone2 = "", string crossStreet = "")
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            var customer = new Customer(customerName, phoneNumber, address, city, state, zipCode,
                                        country, email, phone2, crossStreet);
            _repo.Add(customer);
            return customer;
        }

        public void UpdateCustomer(int actingUserId, int customerId, string customerName, string phoneNumber,
                                   string address, string city, string state, string zipCode, string country = "",
                                   string email = "", string phone2 = "", string crossStreet = "")
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            Customer customer = _repo.GetRequired(customerId);
            customer.UpdateCustomer(customerName, phoneNumber, address, city, state, zipCode,
                                    country, email, phone2, crossStreet);
            _repo.Update(customer);
        }

        public IReadOnlyList<Customer> SearchCustomers(int actingUserId, string? term)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            return _repo.Search(term ?? string.Empty);
        }

        public Customer GetCustomer(int actingUserId, int customerId)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            return _repo.GetRequired(customerId);
        }

        public void DeleteCustomer(int actingUserId, int customerId)
        {
            _auth.Require(actingUserId, Authorizer.AdminOnly);
            Customer customer = _repo.GetRequired(customerId);
            if (customer.Jobs.Count > 0)
                throw new InvalidOperationException("A customer with jobs cannot be deleted.");
            _repo.Remove(customer);
        }

        public Customer? GetCustomer(int me, object customerIds)
        {
            throw new NotImplementedException();
        }
    }
}
