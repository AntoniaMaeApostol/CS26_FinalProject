using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class Customer
    {
        private readonly List<Job> _jobs = new();

        public int CustomerId { get; set; }
        public string CustomerName { get;  set; } = string.Empty;
        public string PhoneNumber { get;  set; } = string.Empty;
        public string Phone2 { get;  set; } = string.Empty;
        public string Email { get;  set; } = string.Empty;
        public string Address { get;  set; } = string.Empty;
        public string City { get;  set; } = string.Empty;
        public string State { get;  set; } = string.Empty;
        public string ZipCode { get;  set; } = string.Empty;
        public string Country { get;  set; } = string.Empty;
        public string CrossStreet { get;  set; } = string.Empty;

        public IReadOnlyList<Job> Jobs => _jobs;

        public Customer() { }

        public Customer(string customerName, string phoneNumber, string address, string city,
                        string state, string zipCode, string country = "", string email = "",
                        string phone2 = "", string crossStreet = "")
        {
            UpdateCustomer(customerName, phoneNumber, address, city, state, zipCode, country, email, phone2, crossStreet);
        }

        public void UpdateCustomer(string customerName, string phoneNumber, string address, string city,
                                   string state, string zipCode, string country = "", string email = "",
                                   string phone2 = "", string crossStreet = "")
        {
            CustomerName = Guard.NotEmpty(customerName, nameof(customerName));
            PhoneNumber = Guard.NotEmpty(phoneNumber, nameof(phoneNumber));
            Address = Guard.NotEmpty(address, nameof(address));
            City = Guard.NotEmpty(city, nameof(city));
            State = (state ?? string.Empty).Trim();
            ZipCode = (zipCode ?? string.Empty).Trim();
            Country = (country ?? string.Empty).Trim();
            Email = (email ?? string.Empty).Trim();
            Phone2 = (phone2 ?? string.Empty).Trim();
            CrossStreet = (crossStreet ?? string.Empty).Trim();
        }

        public string GetFullAddress() =>
            string.Join(", ", new[] { Address, City, State, ZipCode, Country }.Where(s => s.Length > 0));

        public string ViewCustomerDetails() =>
            $"{CustomerName} | {PhoneNumber} | {GetFullAddress()} | Jobs: {_jobs.Count}";

        public void AddJob(Job job) => _jobs.Add(job);
    }
}
