using System;

namespace CliniqAI.Core.Common
{
    public interface ITenantOwned
    {
        Guid TenantId { get; set; }
    }
}
