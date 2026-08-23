using System;
using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities
{
    public class DoctorScheduleException : BaseEntity, ITenantOwned
    {
        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public DateTime ExceptionDate { get; set; }
        public TimeSpan? NewStartTime { get; set; }
        public TimeSpan? NewEndTime { get; set; }
        
        public bool IsDayOff { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
