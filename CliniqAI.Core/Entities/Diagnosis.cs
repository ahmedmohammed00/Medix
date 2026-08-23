using System;
using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities
{
    public class Diagnosis : BaseEntity, ITenantOwned
    {
        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public Guid AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public string IcdCode { get; set; } = string.Empty; // Standard medical billing code
        public string Description { get; set; } = string.Empty;
        public string ClinicalNotes { get; set; } = string.Empty;
    }
}
