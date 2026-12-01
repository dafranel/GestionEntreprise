using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEntreprise.Models
{
    // Association avec la table employes_projets.
    [Table("employes_projets", Schema = "entreprise")]
    public class EmployeProjet
    {
        // Identifiant de l'employé.
        [Column("id_employe")]
        public int IdEmploye { get; set; }

        // Identifiant du projet.
        [Column("id_projet")]
        public int IdProjet { get; set; }

        // Identifiant du rôle.
        [Column("id_role")]
        public int IdRole { get; set; }

        // Relation avec l'employé.
        [ForeignKey(nameof(IdEmploye))]
        public Employe Employe { get; set; } = null!;

        // Relation avec le projet.
        [ForeignKey(nameof(IdProjet))]
        public Projet Projet { get; set; } = null!;

        // Relation avec le rôle.
        [ForeignKey(nameof(IdRole))]
        public Role Role { get; set; } = null!;
    }
}
