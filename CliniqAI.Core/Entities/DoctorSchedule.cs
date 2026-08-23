using System;
using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities
{
    public class DoctorSchedule : BaseEntity, ITenantOwned
    {
        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        // The ID of this schedule will be mapped to the DoctorId 1-to-1 in DbContext
        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public Guid BranchId { get; set; }
        public Branch? Branch { get; set; }

        public int DayOfWeek { get; set; } // 0 = Sunday, 6 = Saturday
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDurationMins { get; set; } = 15;
    }
}
