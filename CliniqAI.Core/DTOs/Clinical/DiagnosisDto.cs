using System;

namespace CliniqAI.Core.DTOs.Clinical
{
    public class CreateDiagnosisDto
    {
        public Guid PatientId { get; set; }
        public Guid AppointmentId { get; set; }
        public string IcdCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ClinicalNotes { get; set; } = string.Empty;
    }

    public class DiagnosisResponseDto
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Guid AppointmentId { get; set; }
        public string IcdCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ClinicalNotes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
