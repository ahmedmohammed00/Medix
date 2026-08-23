using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CliniqAI.Core.DTOs.Patients;
using CliniqAI.Core.Entities;
using CliniqAI.Core.Interfaces;

namespace CliniqAI.Infrastructure.Services
{
    public class PatientService : IPatientService
    {
        private readonly IGenericRepository<Patient> _repository;
        private readonly ITenantService _tenantService;

        public PatientService(IGenericRepository<Patient> repository, ITenantService tenantService)
        {
            _repository = repository;
            _tenantService = tenantService;
        }

        public async Task<PatientResponseDto?> GetByIdAsync(Guid id)
        {
            var patient = await _repository.GetByIdAsync(id);
            if (patient == null) return null;

            return MapToResponse(patient);
        }

        public async Task<IReadOnlyList<PatientResponseDto>> GetAllAsync()
        {
            var patients = await _repository.GetAllAsync();
            return patients.Select(MapToResponse).ToList();
        }

        public async Task<PatientResponseDto> CreateAsync(CreatePatientDto dto)
        {
            var patient = new Patient
            {
                TenantId = _tenantService.GetCurrentTenantId(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address,
                Description = dto.Description,
                Status = Patient.PatientStatus.Active
            };

            await _repository.AddAsync(patient);
            return MapToResponse(patient);
        }

        public async Task UpdateAsync(Guid id, CreatePatientDto dto)
        {
            var patient = await _repository.GetByIdAsync(id);
            if (patient == null) throw new KeyNotFoundException($"Patient with ID {id} not found.");

            patient.FirstName = dto.FirstName;
            patient.LastName = dto.LastName;
            patient.Phone = dto.Phone;
            patient.Email = dto.Email;
            patient.Address = dto.Address;
            patient.Description = dto.Description;
            patient.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(patient);
        }

        public async Task DeleteAsync(Guid id)
        {
            var patient = await _repository.GetByIdAsync(id);
            if (patient == null) throw new KeyNotFoundException($"Patient with ID {id} not found.");

            await _repository.DeleteAsync(patient);
        }

        // Private helper to map Entity -> Response DTO
        private static PatientResponseDto MapToResponse(Patient patient)
        {
            return new PatientResponseDto
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Phone = patient.Phone,
                Email = patient.Email,
                Address = patient.Address,
                Status = patient.Status.ToString()
            };
        }
    }
}
