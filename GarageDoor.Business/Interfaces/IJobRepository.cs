using System;
using System.Collections.Generic;
using System.Text;
using GarageDoor.Domain.Models;

namespace GarageDoor.Business.Interfaces
{
    public interface IJobRepository
    {
        Job? GetById(int jobId);

        IReadOnlyList<Job> GetAll();

        IReadOnlyList<Job> GetMessageJobs(int skip, int take);

        void Add(Job job);

        void Update(Job job);

        void Delete(Job job);
    }
}
