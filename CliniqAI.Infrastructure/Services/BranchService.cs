using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CliniqAI.Core.DTOs.Tenants;
using CliniqAI.Core.Entities;
using CliniqAI.Core.Interfaces;

namespace CliniqAI.Infrastructure.Services
{
    public class BranchService : IBranchService
    {
        private readonly IGenericRepository<Branch> _repository;
        private readonly ITenantService _tenantService;

        public BranchService(IGenericRepository<Branch> repository, ITenantService tenantService)
        {
            _repository = repository;
            _tenantService = tenantService;
        }

        public async Task<BranchResponseDto?> GetByIdAsync(Guid id)
        {
            var branch = await _repository.GetByIdAsync(id);
            if (branch == null) return null;

            return MapToResponse(branch);
        }

        public async Task<IReadOnlyList<BranchResponseDto>> GetAllAsync()
        {
            var branches = await _repository.GetAllAsync();
            return branches.Select(MapToResponse).ToList();
        }

        public async Task<BranchResponseDto> CreateAsync(CreateBranchDto dto)
        {
            var branch = new Branch
            {
                TenantId = _tenantService.GetCurrentTenantId(),
                Name = dto.Name,
                Address = dto.Address ?? string.Empty,
                Phone = dto.Phone ?? string.Empty,
                Email = dto.Email ?? string.Empty,
                Description = dto.Description ?? string.Empty,
                IsActive = true
            };

            await _repository.AddAsync(branch);
            return MapToResponse(branch);
        }

        public async Task UpdateAsync(Guid id, CreateBranchDto dto)
        {
            var branch = await _repository.GetByIdAsync(id);
            if (branch == null) throw new KeyNotFoundException($"Branch with ID {id} not found.");

            branch.Name = dto.Name;
            branch.Address = dto.Address ?? string.Empty;
            branch.Phone = dto.Phone ?? string.Empty;
            branch.Email = dto.Email ?? string.Empty;
            branch.Description = dto.Description ?? string.Empty;
            branch.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(branch);
        }

        public async Task DeleteAsync(Guid id)
        {
            var branch = await _repository.GetByIdAsync(id);
            if (branch == null) throw new KeyNotFoundException($"Branch with ID {id} not found.");

            await _repository.DeleteAsync(branch);
        }

        private static BranchResponseDto MapToResponse(Branch branch)
        {
            return new BranchResponseDto
            {
                Id = branch.Id,
                Name = branch.Name,
                Address = branch.Address,
                Phone = branch.Phone,
                IsActive = branch.IsActive
            };
        }
    }
}
