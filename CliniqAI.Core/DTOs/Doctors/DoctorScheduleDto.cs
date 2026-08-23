using System;

namespace CliniqAI.Core.DTOs.Doctors
{
    public class CreateDoctorScheduleDto
    {
        public Guid BranchId { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDurationMins { get; set; } = 15;
    }

    public class DoctorScheduleResponseDto
    {
        public Guid Id { get; set; }
        public Guid BranchId { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDurationMins { get; set; }
    }
}
