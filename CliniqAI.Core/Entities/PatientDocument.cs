using System;
using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities
{
    public class PatientDocument : BaseEntity, ITenantOwned
    {
        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string DocumentType { get; set; } = string.Empty; // e.g., X-Ray, Lab Result
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty; // This will hold the Supabase Storage URL
    }
}
