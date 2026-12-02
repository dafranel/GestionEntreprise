using GestionEntreprise.Donnees;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Forms;

namespace GestionEntreprise
{
    public partial class Form1 : Form
    {
        // Constructeur de la fenêtre principale.
        public Form1()
        {
            InitializeComponent();

            // Tester la connexion à PostgreSQL au démarrage.
            TesterConnexion();
        }

        // Méthode permettant de vérifier la connexion à la base de données.
        private void TesterConnexion()
        {
            try
            {
                // Créer les options du contexte.
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                // Créer le contexte de base de données.
                using (var db = new ApplicationDbContext(options))
                {
                    // Vérifier si PostgreSQL est accessible.
                    bool connexionReussie = db.Database.CanConnect();

                    if (connexionReussie)
                    {
                        MessageBox.Show(
                            "Connexion à PostgreSQL réussie !",
                            "Test de connexion",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Impossible de se connecter à PostgreSQL.",
                            "Échec de connexion",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                // Afficher le détail de l'erreur rencontrée.
                MessageBox.Show(
                    "Erreur lors de la connexion à PostgreSQL :\n\n"
                    + ex.Message,
                    "Erreur de connexion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
