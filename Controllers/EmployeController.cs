using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SENTECH.GRH.Data.Context;
using SENTECH.GRH.Domain.Entities;
using SENTECH.GRH.Services.Interfaces;
using SENTECH.GRH.Web.Filters;
using SENTECH.GRH.Web.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace SENTECH.GRH.Web.Controllers
{
    [ServiceFilter(typeof(LogActionFilter))]
    public class EmployeController : Controller
    {
        private readonly IEmployeService _employeService;
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public EmployeController(IEmployeService employeService, ApplicationDbContext context)
        {
            _employeService = employeService;
            _context = context;
        }

        // GET: Employe
        public async Task<IActionResult> Index(string searchNom, string searchMatricule, int page = 1)
        {
            var result = await _employeService.GetAllAsync();
            var employes = result.Data.ToList();

            // Filtres
            if (!string.IsNullOrEmpty(searchNom))
                employes = employes.Where(e => e.Nom.Contains(searchNom, System.StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(searchMatricule))
                employes = employes.Where(e => e.Matricule.Contains(searchMatricule, System.StringComparison.OrdinalIgnoreCase)).ToList();

            // Pagination
            var totalItems = employes.Count;
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)PageSize);
            var items = employes.Skip((page - 1) * PageSize).Take(PageSize).ToList();

            // Mapping vers ViewModel
            var viewModels = items.Select(e =>
            {
                var contratActif = e.Contrats?.FirstOrDefault(c => c.DateFin == null || c.DateFin >= System.DateTime.Today);
                return EmployeViewModel.FromEntity(e, contratActif);
            }).ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchNom = searchNom;
            ViewBag.SearchMatricule = searchMatricule;

            return View(viewModels);
        }

        // GET: Employe/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Departements = new SelectList(await _context.Departements.ToListAsync(), "Id", "Nom");
            return View(new EmployeViewModel());
        }

        // POST: Employe/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departements = new SelectList(await _context.Departements.ToListAsync(), "Id", "Nom");
                return View(vm);
            }

            var result = await _employeService.CreerEmployeAsync(vm.ToEntity());
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                ViewBag.Departements = new SelectList(await _context.Departements.ToListAsync(), "Id", "Nom");
                return View(vm);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        // GET: Employe/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _employeService.GetByIdAsync(id);
            if (!result.Success) return NotFound();

            ViewBag.Departements = new SelectList(await _context.Departements.ToListAsync(), "Id", "Nom");
            return View(EmployeViewModel.FromEntity(result.Data));
        }

        // POST: Employe/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeViewModel vm)
        {
            if (id != vm.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Departements = new SelectList(await _context.Departements.ToListAsync(), "Id", "Nom");
                return View(vm);
            }

            var result = await _employeService.ModifierEmployeAsync(vm.ToEntity());
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                ViewBag.Departements = new SelectList(await _context.Departements.ToListAsync(), "Id", "Nom");
                return View(vm);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        // GET: Employe/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var result = await _employeService.GetByIdAsync(id);
            if (!result.Success) return NotFound();

            var contratActif = result.Data.Contrats?.FirstOrDefault(c => c.DateFin == null || c.DateFin >= System.DateTime.Today);
            return View(EmployeViewModel.FromEntity(result.Data, contratActif));
        }

        // GET: Employe/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _employeService.GetByIdAsync(id);
            if (!result.Success) return NotFound();
            return View(EmployeViewModel.FromEntity(result.Data));
        }

        // POST: Employe/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _employeService.SupprimerEmployeAsync(id);
            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        // GET: Employe/AjouterContrat/5
        public async Task<IActionResult> AjouterContrat(int id)
        {
            var result = await _employeService.GetByIdAsync(id);
            if (!result.Success) return NotFound();

            ViewBag.Postes = new SelectList(await _context.Postes.ToListAsync(), "Id", "Intitule");
            ViewBag.EmployeNom = $"{result.Data.Prenom} {result.Data.Nom}";
            return View(new ContratViewModel { EmployeId = id });
        }

        // POST: Employe/AjouterContrat/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterContrat(ContratViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Postes = new SelectList(await _context.Postes.ToListAsync(), "Id", "Intitule");
                return View(vm);
            }

            var result = await _employeService.AjouterContratAsync(vm.EmployeId, vm.ToEntity());
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                ViewBag.Postes = new SelectList(await _context.Postes.ToListAsync(), "Id", "Intitule");
                return View(vm);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Details), new { id = vm.EmployeId });
        }
    }
}