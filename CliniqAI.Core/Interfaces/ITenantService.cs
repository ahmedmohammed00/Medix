using System;

namespace CliniqAI.Core.Interfaces
{
    /// <summary>
    /// Provides the current tenant's ID for multi-tenancy filtering.
    /// Implemented in Infrastructure, injected into DbContext and Services.
    /// </summary>
    public interface ITenantService
    {
        Guid GetCurrentTenantId();
    }
}
