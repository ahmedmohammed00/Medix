using System.Threading.Tasks;
using CliniqAI.Core.DTOs.Auth;

namespace CliniqAI.Core.Interfaces
{
    public interface IAuthService
    {
        /// <summary>
        /// Authenticate a user with email and password.
        /// </summary>
        Task<AuthResponseDto> LoginAsync(LoginDto dto);

        /// <summary>
        /// Register a brand new clinic (tenant) + its first Admin user.
        /// </summary>
        Task<AuthResponseDto> RegisterTenantAsync(RegisterTenantDto dto);

        /// <summary>
        /// Admin-only: Invite a Doctor or Receptionist to the current tenant.
        /// </summary>
        Task<AuthResponseDto> InviteUserAsync(InviteUserDto dto, string currentUserId);

        /// <summary>
        /// Sign out the current user.
        /// </summary>
        Task LogoutAsync();
    }
}
