using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CliniqAI.Core.DTOs.Clinical;
using CliniqAI.Core.Entities;
using CliniqAI.Core.Interfaces;
using static CliniqAI.Core.Entities.Appointment;

namespace CliniqAI.Infrastructure.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IGenericRepository<Appointment> _repository;
        private readonly ITenantService _tenantService;

        public AppointmentService(IGenericRepository<Appointment> repository, ITenantService tenantService)
        {
            _repository = repository;
            _tenantService = tenantService;
        }

        public async Task<AppointmentResponseDto?> GetByIdAsync(Guid id)
        {
            var appointment = await _repository.GetByIdAsync(id);
            if (appointment == null) return null;

            return MapToResponse(appointment);
        }

        public async Task<IReadOnlyList<AppointmentResponseDto>> GetAllAsync()
        {
            var appointments = await _repository.GetAllAsync();
            return appointments.Select(MapToResponse).ToList();
        }

        public async Task<AppointmentResponseDto> CreateAsync(CreateAppointmentDto dto)
        {
            var appointment = new Appointment
            {
                TenantId = _tenantService.GetCurrentTenantId(),
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Reason = dto.Reason,
                Status = AppointmentStatus.Pending
            };

            await _repository.AddAsync(appointment);
            return MapToResponse(appointment);
        }

        public async Task UpdateAsync(Guid id, CreateAppointmentDto dto)
        {
            var appointment = await _repository.GetByIdAsync(id);
            if (appointment == null) throw new KeyNotFoundException($"Appointment with ID {id} not found.");

            appointment.PatientId = dto.PatientId;
            appointment.DoctorId = dto.DoctorId;
            appointment.StartTime = dto.StartTime;
            appointment.EndTime = dto.EndTime;
            appointment.Reason = dto.Reason;
            appointment.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(appointment);
        }

        public async Task DeleteAsync(Guid id)
        {
            var appointment = await _repository.GetByIdAsync(id);
            if (appointment == null) throw new KeyNotFoundException($"Appointment with ID {id} not found.");

            await _repository.DeleteAsync(appointment);
        }

        private static AppointmentResponseDto MapToResponse(Appointment appointment)
        {
            return new AppointmentResponseDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                StartTime = appointment.StartTime,
                EndTime = appointment.EndTime,
                Reason = appointment.Reason,
                Status = appointment.Status.ToString()
            };
        }
    }
}
