using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CliniqAI.Core.DTOs.Doctors;

namespace CliniqAI.Core.Interfaces
{
    public interface IDoctorService
    {
        Task<DoctorResponseDto?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<DoctorResponseDto>> GetAllAsync();
        Task<DoctorResponseDto> CreateAsync(CreateDoctorDto dto);
        Task UpdateAsync(Guid id, CreateDoctorDto dto);
        Task DeleteAsync(Guid id);
    }
}
