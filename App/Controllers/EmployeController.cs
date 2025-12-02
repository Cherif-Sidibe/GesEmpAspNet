using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Data;
using Models;

namespace Controllers
{
    public class EmployeController : Controller
    {
        private readonly GesEmpDbContext _context;

        public EmployeController(GesEmpDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? departementId, string? numero, string? statut, int page = 1, int pageSize = 5)
        {
            var query = _context.Employes
                .Include(e => e.Departement)
                .AsQueryable();

            if (departementId.HasValue)
            {
                query = query.Where(e => e.DepartementId == departementId.Value);

                var departement = _context.Departements
                    .FirstOrDefault(d => d.Id == departementId.Value);

                ViewBag.DepartementName = departement?.Name ?? $"Département #{departementId.Value}";
            }
            else
            {
                ViewBag.DepartementName = "Tous les départements";
            }

            if (!string.IsNullOrWhiteSpace(numero))
            {
                query = query.Where(e => e.Numero.Contains(numero));
            }

            if (!string.IsNullOrEmpty(statut))
            {
                if (statut.Equals("actif", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(e => e.IsActive);
                }
                else if (statut.Equals("inactif", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(e => !e.IsActive);
                }
            }

            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 5;

            var totalItems = query.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var employes = query
                .OrderByDescending(e => e.DateCreation)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.DepartementId = departementId;
            ViewBag.Numero = numero;
            ViewBag.Statut = statut;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;

            ViewBag.Departements = _context.Departements
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .ToList();

            return View(employes);
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}
