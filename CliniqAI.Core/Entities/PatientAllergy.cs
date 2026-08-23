using System;
using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities
{
    public class PatientAllergy : BaseEntity, ITenantOwned
    {
        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string Allergen { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Reaction { get; set; } = string.Empty;
    }
}
