using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Supabase;
using CliniqAI.Core.Entities;
using CliniqAI.Core.Interfaces;
using CliniqAI.Infrastructure.Services;

namespace CliniqAI.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Configure Supabase Client
            var supabaseUrl = configuration["Supabase:Url"];
            var supabaseKey = configuration["Supabase:Key"];
            var options = new SupabaseOptions { AutoConnectRealtime = true };
            services.AddSingleton(provider => new Client(supabaseUrl!, supabaseKey!, options));

            // 2. Configure Entity Framework Core with PostgreSQL
            var connectionString = configuration["ConnectionStrings:DefaultConnection"];
            services.AddDbContext<Persistence.ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString));

            // 3. Configure ASP.NET Core Identity
            services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<Persistence.ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // 4. Configure login/logout cookie paths for MVC
            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Auth/Login";
                options.LogoutPath = "/Auth/Logout";
                options.AccessDeniedPath = "/Auth/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
            });

            // 5. Register the Current Tenant Service
            services.AddHttpContextAccessor();
            services.AddScoped<ITenantService, CurrentTenantService>();

            // 6. Register the Generic Repository
            services.AddScoped(typeof(IGenericRepository<>), typeof(Repositories.GenericRepository<>));

            // 7. Register Domain Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IBranchService, BranchService>();

            return services;
        }
    }
}
