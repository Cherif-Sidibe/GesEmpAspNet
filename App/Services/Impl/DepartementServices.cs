using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Data;
using Models;

namespace Services
{
    public class DepartementServices : IDepartementServices
    {
        private readonly GesEmpDbContext _context;
        private readonly ILogger<DepartementServices> _logger;
        public DepartementServices(GesEmpDbContext context, ILogger<DepartementServices> logger)
        {
            _context = context;
            _logger = logger;
        }
        public IEnumerable<Departement> GetAllDepartements()
        {
            try
            {
                return _context.Departements
                    .Include(d => d.Employes)
                    .Where(d => d.IsActive)
                    .OrderByDescending(d => d.DateCreation)
                    .ToList();

            }
            catch (Exception)
            {
                _logger.LogError("Erreur lors de la récupération des départements.");
                throw;
            }
        }

        public void CreateDepartement(string name)
        {
            try
            {
                var departement = new Departement
                {
                    Name = name,
                    DateCreation = DateTime.Now,
                    IsActive = true
                };

                _context.Departements.Add(departement);
                _context.SaveChanges();
            }
            catch (Exception)
            {
                _logger.LogError("Erreur lors de la création du département.");
                throw;
            }
        }
    }
}