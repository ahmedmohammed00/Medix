using System;
using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities
{
    public class Branch : BaseEntity, ITenantOwned
    {
        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; } // The Navigation Property back to Tenant

        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Description { get; set; }
        
        public bool IsActive { get; set; } = true;
    }
}