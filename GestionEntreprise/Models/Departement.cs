using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEntreprise.Models
{
    // Association de la classe à la table PostgreSQL.
    [Table("departements", Schema = "entreprise")]
    public class Departement
    {
        // Clé primaire du département.
        [Key]
        [Column("id_departement")]
        public int IdDepartement { get; set; }

        // Nom obligatoire du département.
        // Longueur maximale : 255 caractères.
        [Required]
        [MaxLength(255)]
        [Column("nom_departement")]
        public string NomDepartement { get; set; } = string.Empty;
    }
}
