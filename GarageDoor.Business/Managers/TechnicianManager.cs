using GarageDoor.Business.Interfaces;
using GarageDoor.Business.Security;
using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Managers
{
    public class TechnicianManager
    {
        private readonly IUserRepository _repo;
        private readonly Authorizer _auth;

        public TechnicianManager(IUserRepository repo, Authorizer auth)
        {
            _repo = Guard.NotNull(repo, nameof(repo));
            _auth = Guard.NotNull(auth, nameof(auth));
        }

        // the signed-in technician
        public IReadOnlyList<Job> GetAssignedJobs(int technicianId)
        {
            _auth.Require(technicianId, Role.Technician);
            return _repo.GetRequiredTechnician(technicianId).ViewAssignedJobs();
        }

        // the signed-in technician
        public IReadOnlyList<Appointment> GetSchedule(int technicianId)
        {
            _auth.Require(technicianId, Role.Technician);
            return _repo.GetRequiredTechnician(technicianId).ViewSchedule();
        }

        public void UpdateAvailability(int actingUserId, int technicianId, Availability availability)
        {
            User actor = _auth.Require(actingUserId);
            if (actor.Role == Role.Technician && actor.UserId != technicianId)
                throw new UnauthorizedAccessException("You can only change your own availability.");

            Technician tech = _repo.GetRequiredTechnician(technicianId);
            tech.UpdateAvailability(availability);
            _repo.Update(tech);
        }

        public void SetTechColor(int actingUserId, int technicianId, string color)
        {
            User actor = _auth.Require(actingUserId);
            if (actor.Role != Role.Admin && actor.UserId != technicianId)
                throw new UnauthorizedAccessException("Only an admin or the technician can change the color.");

            Technician tech = _repo.GetRequiredTechnician(technicianId);
            tech.SetTechColor(color);
            _repo.Update(tech);
        }

        public IReadOnlyList<Technician> GetAvailableTechnicians(int actingUserId, DateTime date, TimeSpan start, TimeSpan end)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            return _repo.GetByRole(Role.Technician).OfType<Technician>()
                        .Where(t => t.IsFreeAt(date, start, end)).ToList();
        }
    }
}
