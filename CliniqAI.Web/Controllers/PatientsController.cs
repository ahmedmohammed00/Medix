using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CliniqAI.Core.Interfaces;
using CliniqAI.Core.DTOs.Patients;

namespace CliniqAI.Web.Controllers
{
    [Authorize]
    public class PatientsController : Controller
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // GET: /Patients
        public async Task<IActionResult> Index()
        {
            var patients = await _patientService.GetAllAsync();
            return View(patients);
        }

        // GET: /Patients/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            var patient = await _patientService.GetByIdAsync(id);
            if (patient == null) return NotFound();

            return View(patient);
        }

        // GET: /Patients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Patients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePatientDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            await _patientService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Patients/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var patient = await _patientService.GetByIdAsync(id);
            if (patient == null) return NotFound();

            // Map response back to create DTO for the edit form
            var dto = new CreatePatientDto
            {
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Phone = patient.Phone,
                Email = patient.Email,
                Address = patient.Address
            };
            ViewBag.PatientId = id;
            return View(dto);
        }

        // POST: /Patients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CreatePatientDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _patientService.UpdateAsync(id, dto);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: /Patients/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _patientService.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
