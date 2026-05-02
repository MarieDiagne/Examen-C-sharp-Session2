using System;
using System.ComponentModel.DataAnnotations;
using SENTECH.GRH.Domain.Entities;
using SENTECH.GRH.Domain.Entities.Enums;

namespace SENTECH.GRH.Web.ViewModels
{
    public class EmployeViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le matricule est obligatoire")]
        [Display(Name = "Matricule")]
        public string? Matricule { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [Display(Name = "Nom")]
        public string? Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [Display(Name = "Prénom")]
        public string? Prenom { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "La date de naissance est obligatoire")]
        [Display(Name = "Date de naissance")]
        [DataType(DataType.Date)]
        public DateTime DateNaissance { get; set; }

        [Required(ErrorMessage = "Le genre est obligatoire")]
        [Display(Name = "Genre")]
        public string? Genre { get; set; }

        [Required(ErrorMessage = "Le département est obligatoire")]
        [Display(Name = "Département")]
        public int DepartementId { get; set; }

        // Infos affichage uniquement — pas de validation
        public string? DepartementNom { get; set; }
        public string? ContratStatut { get; set; }
        public TypeContrat? TypeContratActif { get; set; }

        public static EmployeViewModel FromEntity(Employe e, Contrat? contratActif = null)
        {
            return new EmployeViewModel
            {
                Id = e.Id,
                Matricule = e.Matricule,
                Nom = e.Nom,
                Prenom = e.Prenom,
                Email = e.Email,
                DateNaissance = e.DateNaissance,
                Genre = e.Genre,
                DepartementId = e.DepartementId,
                DepartementNom = e.Departement?.Nom,
                TypeContratActif = contratActif?.TypeContrat,
                ContratStatut = contratActif == null ? "Sans contrat" : contratActif.TypeContrat.ToString()
            };
        }

        public Employe ToEntity()
        {
            return new Employe
            {
                Id = Id,
                Matricule = Matricule!,
                Nom = Nom!,
                Prenom = Prenom!,
                Email = Email!,
                DateNaissance = DateNaissance,
                Genre = Genre!,
                DepartementId = DepartementId
            };
        }
    }
}