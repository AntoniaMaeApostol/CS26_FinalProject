using GarageDoor.Business.Interfaces;
using GarageDoor.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Managers
{
    internal static class RepositoryExtensions
    {
        public static Job GetRequired(this IJobRepository repo, int jobId) =>
     repo.GetById(jobId) ?? throw new KeyNotFoundException($"Job {jobId} was not found.");

        public static Customer GetRequired(this ICustomerRepository repo, int customerId) =>
            repo.GetById(customerId) ?? throw new KeyNotFoundException($"Customer {customerId} was not found.");

        public static Technician GetRequiredTechnician(this IUserRepository repo, int technicianId) =>
            repo.GetById(technicianId) as Technician
            ?? throw new KeyNotFoundException($"Technician {technicianId} was not found.");
    }
}
