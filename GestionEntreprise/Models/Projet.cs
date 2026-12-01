using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEntreprise.Models
{
    // Association avec la table projets du schéma entreprise.
    [Table("projets", Schema = "entreprise")]
    public class Projet
    {
        // Clé primaire du projet.
        [Key]
        [Column("id_projet")]
        public int IdProjet { get; set; }

        // Nom obligatoire du projet.
        [Required]
        [MaxLength(255)]
        [Column("nom_projet")]
        public string NomProjet { get; set; } = string.Empty;

        // Date de début du projet.
        [Column("date_debut", TypeName = "date")]
        public DateOnly DateDebut { get; set; }

        // Date de fin facultative.
        [Column("date_fin", TypeName = "date")]
        public DateOnly? DateFin { get; set; }
    }
}
