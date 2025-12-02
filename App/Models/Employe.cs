using System;
using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Employe

    {
        public int Id { get; set; }
        public string Numero { get; set; }

        [Required(ErrorMessage = "Le nom complet est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom complet ne peut pas dépasser 100 caractères")]
        public string NomComplet { get; set; }

        [Required(ErrorMessage = "Le numéro de téléphone est obligatoire")]
        [RegularExpression(@"^[7][0-9]{7}$", ErrorMessage = "Le numéro de téléphone doit être un numéro de téléphone valide")]
        public string Telephone { get; set; }

        public string Addresse { get; set; }

        [Required(ErrorMessage = "La date d'embauche est obligatoire")]
        public DateTime DateEmbauche { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public int DepartementId { get; set; }

        public virtual Departement Departement { get; set; }
    }
}