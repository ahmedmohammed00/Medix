using System;

namespace CliniqAI.Core.DTOs.Patients
{
    public class CreatePatientConditionDto
    {
        public string ConditionName { get; set; } = string.Empty;
        public DateTime DiagnosedDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public bool IsActiveCondition { get; set; } = true;
    }

    public class PatientConditionResponseDto
    {
        public Guid Id { get; set; }
        public string ConditionName { get; set; } = string.Empty;
        public DateTime DiagnosedDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public bool IsActiveCondition { get; set; }
    }
}
