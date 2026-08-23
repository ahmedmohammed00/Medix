using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CliniqAI.Core.DTOs.Patients;

namespace CliniqAI.Core.Interfaces
{
    public interface IPatientService
    {
        Task<PatientResponseDto?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<PatientResponseDto>> GetAllAsync();
        Task<PatientResponseDto> CreateAsync(CreatePatientDto dto);
        Task UpdateAsync(Guid id, CreatePatientDto dto);
        Task DeleteAsync(Guid id);
    }
}
