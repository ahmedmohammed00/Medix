using System;
using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities
{
    public class PatientCondition : BaseEntity, ITenantOwned
    {
        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string ConditionName { get; set; } = string.Empty; // e.g., Diabetes, Hypertension
        public DateTime DiagnosedDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public bool IsActiveCondition { get; set; } = true;
    }
}
