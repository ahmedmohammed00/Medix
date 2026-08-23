using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using CliniqAI.Core.Entities;
using CliniqAI.Core.Interfaces;

namespace CliniqAI.Infrastructure.Services
{
    /// <summary>
    /// Extracts the current tenant ID from the logged-in user's claims.
    /// The tenant_id claim is added at login time.
    /// Falls back to a default ID for development/unauthenticated requests.
    /// </summary>
    public class CurrentTenantService : ITenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentTenantService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid GetCurrentTenantId()
        {
            // Try to get tenant_id from the user's claims (set at login)
            var tenantClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("tenant_id");

            if (tenantClaim != null && Guid.TryParse(tenantClaim.Value, out var tenantId))
            {
                return tenantId;
            }

            // Fallback for development / unauthenticated requests
            return Guid.Parse("00000000-0000-0000-0000-000000000009");
        }
    }
}
