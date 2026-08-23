using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CliniqAI.Core.Interfaces;
using CliniqAI.Core.DTOs.Tenants;

namespace CliniqAI.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BranchesController : Controller
    {
        private readonly IBranchService _branchService;

        public BranchesController(IBranchService branchService)
        {
            _branchService = branchService;
        }

        // GET: /Branches
        public async Task<IActionResult> Index()
        {
            var branches = await _branchService.GetAllAsync();
            return View(branches);
        }

        // GET: /Branches/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            var branch = await _branchService.GetByIdAsync(id);
            if (branch == null) return NotFound();

            return View(branch);
        }

        // GET: /Branches/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Branches/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBranchDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            await _branchService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Branches/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var branch = await _branchService.GetByIdAsync(id);
            if (branch == null) return NotFound();

            var dto = new CreateBranchDto
            {
                Name = branch.Name,
                Address = branch.Address,
                Phone = branch.Phone
            };
            ViewBag.BranchId = id;
            return View(dto);
        }

        // POST: /Branches/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CreateBranchDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _branchService.UpdateAsync(id, dto);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: /Branches/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _branchService.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
