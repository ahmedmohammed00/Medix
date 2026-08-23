using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CliniqAI.Core.Entities;
using CliniqAI.Core.Interfaces;

namespace CliniqAI.Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        private readonly Guid _currentTenantId;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ITenantService tenantService) : base(options)
        {
            _currentTenantId = tenantService.GetCurrentTenantId();
        }

        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        
        // --- Child Domain Entities ---
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<DoctorScheduleException> DoctorScheduleExceptions { get; set; }
        public DbSet<PatientAllergy> PatientAllergies { get; set; }
        public DbSet<PatientDocument> PatientDocuments { get; set; }
        public DbSet<PatientCondition> PatientConditions { get; set; }
        public DbSet<Diagnosis> Diagnoses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            base.OnModelCreating(modelBuilder);

            // Global Query Filters for Top-Level Entities
            modelBuilder.Entity<Branch>().HasQueryFilter(b => b.TenantId == _currentTenantId);
            modelBuilder.Entity<Doctor>().HasQueryFilter(d => d.TenantId == _currentTenantId);
            modelBuilder.Entity<Patient>().HasQueryFilter(p => p.TenantId == _currentTenantId);
            modelBuilder.Entity<Appointment>().HasQueryFilter(a => a.TenantId == _currentTenantId);
            modelBuilder.Entity<DoctorSchedule>().HasQueryFilter(s => s.TenantId == _currentTenantId);
            modelBuilder.Entity<DoctorScheduleException>().HasQueryFilter(e => e.TenantId == _currentTenantId);
            
            // Global Query Filters for Patient Child Entities
            modelBuilder.Entity<PatientAllergy>().HasQueryFilter(x => x.TenantId == _currentTenantId);
            modelBuilder.Entity<PatientDocument>().HasQueryFilter(x => x.TenantId == _currentTenantId);
            modelBuilder.Entity<PatientCondition>().HasQueryFilter(x => x.TenantId == _currentTenantId);
            modelBuilder.Entity<Diagnosis>().HasQueryFilter(x => x.TenantId == _currentTenantId);

            // Global Query Filter for AppUser (multi-tenant)
            modelBuilder.Entity<AppUser>().HasQueryFilter(u => u.TenantId == _currentTenantId);

            // Configure 1-to-1 mapping for Doctor and DoctorSchedule
            modelBuilder.Entity<DoctorSchedule>()
                .HasOne(s => s.Doctor)
                .WithOne()
                .HasForeignKey<DoctorSchedule>(s => s.DoctorId);
        }
    }
}
