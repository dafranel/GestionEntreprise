using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEntreprise.Models
{
    // Association avec la table roles du schéma entreprise.
    [Table("roles", Schema = "entreprise")]
    public class Role
    {
        // Clé primaire du rôle.
        [Key]
        [Column("id_role")]
        public int IdRole { get; set; }

        // Nom obligatoire du rôle.
        [Required]
        [MaxLength(255)]
        [Column("nom_role")]
        public string NomRole { get; set; } = string.Empty;
    }
}
