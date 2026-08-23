using System;
using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities
{
    public class Appointment : BaseEntity, ITenantOwned
    {
        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Reason { get; set; } = string.Empty;
        public AppointmentStatus Status { get; set; }

        public enum AppointmentStatus {
            Pending,
            Confirmed,
            Cancelled,
            Completed,
            NoShow
        }
    }
}
