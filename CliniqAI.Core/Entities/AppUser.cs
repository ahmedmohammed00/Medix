using System;
using Microsoft.AspNetCore.Identity;
using CliniqAI.Core.Common;

namespace CliniqAI.Core.Entities
{
    /// <summary>
    /// Extends ASP.NET Core Identity's IdentityUser with multi-tenancy and clinic-specific fields.
    /// The Id (string) is inherited from IdentityUser. TenantId links this user to a specific clinic.
    /// </summary>
    public class AppUser : IdentityUser, ITenantOwned
    {
        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum UserRole
    {
        Admin,
        Doctor,
        Receptionist
    }
}
