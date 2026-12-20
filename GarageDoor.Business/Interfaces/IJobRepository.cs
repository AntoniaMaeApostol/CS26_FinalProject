using GarageDoor.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Interfaces
{
    public interface IJobRepository
    {
        Job? GetById(int jobId);
        IReadOnlyList<Job> GetAll();
        void Add(Job job);
        void Update(Job job);
    }
}
