using System;

namespace CliniqAI.Core.DTOs.Patients
{
    public class CreatePatientAllergyDto
    {
        public string Allergen { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Reaction { get; set; } = string.Empty;
    }

    public class PatientAllergyResponseDto
    {
        public Guid Id { get; set; }
        public string Allergen { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Reaction { get; set; } = string.Empty;
    }
}
