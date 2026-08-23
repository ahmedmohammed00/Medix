using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities;

public class Doctor : BaseEntity, ITenantOwned{
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

        public enum DoctorStatus {
            Available,
            OnLeave,
            Consulting
        }

        public DoctorStatus Status { get; set; }
        public bool IsActive { get; set; } = true;
}
