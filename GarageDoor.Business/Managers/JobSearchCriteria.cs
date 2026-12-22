using GarageDoor.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Managers
{ 
    public enum JobSearchDateType

    
{
    JobDate,             
    AppointmentDate,    
    DateCreated,        
    LastUpdated         
}

   //for show dropdown
    public enum JobShowFilter
    {
        AllJobs,
        OpenJobs,          
        CompletedJobs,
        CancelledJobs,
        WithAppointment,  
        WithoutAppointment,
        NoTechnician,       
        BalanceDue         
    }
    public class JobSearchCriteria
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public JobSearchDateType DateType { get; set; } = JobSearchDateType.JobDate;

        public int? JobId { get; set; }                      // exact match
        public string Phone { get; set; } = string.Empty;    // the text fields match any part of the value
        public string Company { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Item { get; set; } = string.Empty;     
        public int? TechnicianId { get; set; }
        public JobStatus? Status { get; set; }
        public JobShowFilter Show { get; set; } = JobShowFilter.AllJobs;
    }
}
