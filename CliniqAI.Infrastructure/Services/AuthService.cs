using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using CliniqAI.Core.DTOs.Auth;
using CliniqAI.Core.Entities;
using CliniqAI.Core.Interfaces;

namespace CliniqAI.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IGenericRepository<Tenant> _tenantRepository;

        public AuthService(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            IGenericRepository<Tenant> tenantRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _tenantRepository = tenantRepository;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !user.IsActive)
            {
                return new AuthResponseDto { Success = false, Message = "Invalid email or password." };
            }

            var result = await _signInManager.PasswordSignInAsync(user, dto.Password, dto.RememberMe, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return new AuthResponseDto { Success = false, Message = "Invalid email or password." };
            }

            var roles = await _userManager.GetRolesAsync(user);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful.",
                UserId = user.Id,
                Email = user.Email,
                Role = roles.FirstOrDefault()
            };
        }

        public async Task<AuthResponseDto> RegisterTenantAsync(RegisterTenantDto dto)
        {
            // 1. Create the Tenant (clinic)
            var tenant = new Tenant
            {
                Name = dto.ClinicName,
                Email = dto.Email,
                Phone = dto.ClinicPhone,
                Address = dto.ClinicAddress,
                Status = TenantStatus.Trial,
                IsActive = true
            };
            await _tenantRepository.AddAsync(tenant);

            // 2. Ensure the "Admin" role exists
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // 3. Create the Admin user linked to this tenant
            var user = new AppUser
            {
                TenantId = tenant.Id,
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto { Success = false, Message = errors };
            }

            // 4. Assign the Admin role
            await _userManager.AddToRoleAsync(user, "Admin");

            // 5. Auto sign-in
            await _signInManager.SignInAsync(user, isPersistent: false);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Clinic registered successfully! You are now the Admin.",
                UserId = user.Id,
                Email = user.Email,
                Role = "Admin"
            };
        }

        public async Task<AuthResponseDto> InviteUserAsync(InviteUserDto dto, string currentUserId)
        {
            // 1. Get the current admin's tenant
            var admin = await _userManager.FindByIdAsync(currentUserId);
            if (admin == null)
            {
                return new AuthResponseDto { Success = false, Message = "Admin user not found." };
            }

            // 2. Validate the role
            var role = dto.Role;
            if (role != "Doctor" && role != "Receptionist")
            {
                return new AuthResponseDto { Success = false, Message = "Role must be 'Doctor' or 'Receptionist'." };
            }

            // 3. Ensure the role exists
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }

            // 4. Create the new user under the same tenant
            var newUser = new AppUser
            {
                TenantId = admin.TenantId,
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(newUser, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto { Success = false, Message = errors };
            }

            // 5. Assign the role
            await _userManager.AddToRoleAsync(newUser, role);

            return new AuthResponseDto
            {
                Success = true,
                Message = $"{role} '{dto.FullName}' has been added to your clinic.",
                UserId = newUser.Id,
                Email = newUser.Email,
                Role = role
            };
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
