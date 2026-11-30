using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEntreprise.Models
{
    // Association avec la table employes du schéma entreprise.
    [Table("employes", Schema = "entreprise")]
    public class Employe
    {
        // Clé primaire de l'employé.
        [Key]
        [Column("id_employe")]
        public int IdEmploye { get; set; }

        // Prénom obligatoire de l'employé.
        [Required]
        [MaxLength(255)]
        [Column("prenom")]
        public string Prenom { get; set; } = string.Empty;

        // Nom obligatoire de l'employé.
        [Required]
        [MaxLength(255)]
        [Column("nom")]
        public string Nom { get; set; } = string.Empty;

        // Date d'embauche obligatoire.
        [Column("date_embauche", TypeName = "date")]
        public DateOnly DateEmbauche { get; set; }

        // Date de fin d'emploi facultative.
        [Column("date_fin_emploi", TypeName = "date")]
        public DateOnly? DateFinEmploi { get; set; }

        // Identifiant du département, facultatif.
        [Column("id_departement")]
        public int? IdDepartement { get; set; }

        // Salaire facultatif.
        [Column("salaire", TypeName = "numeric(12,2)")]
        public decimal? Salaire { get; set; }

        // Relation avec l'entité Departement.
        [ForeignKey(nameof(IdDepartement))]
        public Departement? Departement { get; set; }
    }
}
