using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CliniqAI.Core.DTOs.Tenants;

namespace CliniqAI.Core.Interfaces
{
    public interface IBranchService
    {
        Task<BranchResponseDto?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<BranchResponseDto>> GetAllAsync();
        Task<BranchResponseDto> CreateAsync(CreateBranchDto dto);
        Task UpdateAsync(Guid id, CreateBranchDto dto);
        Task DeleteAsync(Guid id);
    }
}
