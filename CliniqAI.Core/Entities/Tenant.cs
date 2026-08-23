using System.Collections.Generic;
using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities
{
    public class Tenant : BaseEntity
    {
        // Required fields
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Optional fields
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Description { get; set; }

        // Enums prevent typos!
        public TenantStatus Status { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public ICollection<Branch>? Branches { get; set; }
    }

    public enum TenantStatus
    {
        Trial,
        Active,
        Suspended
    }
}
