using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Services;
using Models;
namespace Controllers
{
    public class DepartementController : Controller
    {
        private readonly IDepartementServices _departementServices;

        private readonly ILogger<DepartementController> _logger;

        public DepartementController(IDepartementServices departementServices, ILogger<DepartementController> logger)
        {
            _departementServices = departementServices;
            _logger = logger ;
        }
        public IActionResult Index(int page = 1, int pageSize = 5)
        {
            try
            {
                var allDepartements = _departementServices.GetAllDepartements().ToList();

                if (page < 1) page = 1;
                if (pageSize <= 0) pageSize = 5;

                var totalItems = allDepartements.Count;
                var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
                if (totalPages == 0) totalPages = 1;
                if (page > totalPages) page = totalPages;

                var departementsPage = allDepartements
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.Page = page;
                ViewBag.TotalPages = totalPages;

                return View(departementsPage);
            }
            catch (Exception)
            {
                _logger.LogError("Erreur lors de la récupération des départements.");

                return View(new List<Departement>());
                throw;
            }

        }
        [HttpPost]
        public IActionResult Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("Name", "Le nom du département est obligatoire.");
            }

            if (!ModelState.IsValid)
            {
                var departements = _departementServices.GetAllDepartements();
                return View("Index", departements);
            }

            try
            {
                _departementServices.CreateDepartement(name);
                TempData["SuccessMessage"] = "Département créé avec succès.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                _logger.LogError("Erreur lors de la création du département.");
                ModelState.AddModelError(string.Empty, "Une erreur est survenue lors de la création du département.");
                var departements = _departementServices.GetAllDepartements();
                return View("Index", departements);
            }
        }
    }
}

