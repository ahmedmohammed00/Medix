using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CliniqAI.Core.DTOs.Doctors;
using CliniqAI.Core.Entities;
using CliniqAI.Core.Interfaces;

namespace CliniqAI.Infrastructure.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _repository;
        private readonly ITenantService _tenantService;

        public DoctorService(IGenericRepository<Doctor> repository, ITenantService tenantService)
        {
            _repository = repository;
            _tenantService = tenantService;
        }

        public async Task<DoctorResponseDto?> GetByIdAsync(Guid id)
        {
            var doctor = await _repository.GetByIdAsync(id);
            if (doctor == null) return null;

            return MapToResponse(doctor);
        }

        public async Task<IReadOnlyList<DoctorResponseDto>> GetAllAsync()
        {
            var doctors = await _repository.GetAllAsync();
            return doctors.Select(MapToResponse).ToList();
        }

        public async Task<DoctorResponseDto> CreateAsync(CreateDoctorDto dto)
        {
            var doctor = new Doctor
            {
                TenantId = _tenantService.GetCurrentTenantId(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Description = dto.Description,
                Status = Doctor.DoctorStatus.Available,
                IsActive = true
            };

            await _repository.AddAsync(doctor);
            return MapToResponse(doctor);
        }

        public async Task UpdateAsync(Guid id, CreateDoctorDto dto)
        {
            var doctor = await _repository.GetByIdAsync(id);
            if (doctor == null) throw new KeyNotFoundException($"Doctor with ID {id} not found.");

            doctor.FirstName = dto.FirstName;
            doctor.LastName = dto.LastName;
            doctor.Email = dto.Email;
            doctor.Phone = dto.Phone;
            doctor.Address = dto.Address;
            doctor.Description = dto.Description;
            doctor.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(doctor);
        }

        public async Task DeleteAsync(Guid id)
        {
            var doctor = await _repository.GetByIdAsync(id);
            if (doctor == null) throw new KeyNotFoundException($"Doctor with ID {id} not found.");

            await _repository.DeleteAsync(doctor);
        }

        private static DoctorResponseDto MapToResponse(Doctor doctor)
        {
            return new DoctorResponseDto
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                Email = doctor.Email,
                Phone = doctor.Phone,
                Status = doctor.Status.ToString()
            };
        }
    }
}
