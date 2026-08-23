using System;

namespace CliniqAI.Core.DTOs.Auth
{
    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }

    public class RegisterTenantDto
    {
        // Clinic (Tenant) Info
        public string ClinicName { get; set; } = string.Empty;
        public string? ClinicPhone { get; set; }
        public string? ClinicAddress { get; set; }

        // Admin User Info
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class InviteUserDto
    {
        // Only Admins can use this to invite Doctors/Receptionists
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Doctor" or "Receptionist"
    }

    public class AuthResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }
}
