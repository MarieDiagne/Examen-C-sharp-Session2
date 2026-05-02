using System;
using System.ComponentModel.DataAnnotations;
using SENTECH.GRH.Domain.Entities;
using SENTECH.GRH.Domain.Entities.Enums;

namespace SENTECH.GRH.Web.ViewModels
{
    public class ContratViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Type de contrat")]
        public TypeContrat TypeContrat { get; set; }

        [Required]
        [Display(Name = "Date de début")]
        [DataType(DataType.Date)]
        public DateTime DateDebut { get; set; }

        [Display(Name = "Date de fin")]
        [DataType(DataType.Date)]
        public DateTime? DateFin { get; set; }

        [Required]
        [Display(Name = "Salaire de base")]
        public decimal SalaireBase { get; set; }

        [Display(Name = "Période d'essai")]
        public bool PeriodeEssai { get; set; }

        [Required]
        [Display(Name = "Poste")]
        public int PosteId { get; set; }

        public int EmployeId { get; set; }

        public Contrat ToEntity() => new Contrat
        {
            Id = Id,
            TypeContrat = TypeContrat,
            DateDebut = DateDebut,
            DateFin = DateFin,
            SalaireBase = SalaireBase,
            PeriodeEssai = PeriodeEssai,
            PosteId = PosteId,
            EmployeId = EmployeId
        };
    }
}