using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CliniqAI.Core.DTOs.Clinical;

namespace CliniqAI.Core.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentResponseDto?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<AppointmentResponseDto>> GetAllAsync();
        Task<AppointmentResponseDto> CreateAsync(CreateAppointmentDto dto);
        Task UpdateAsync(Guid id, CreateAppointmentDto dto);
        Task DeleteAsync(Guid id);
    }
}
