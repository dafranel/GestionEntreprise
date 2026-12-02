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

            dgvDonnees.ColumnHeadersVisible = true;

            // Générer automatiquement les colonnes.
            dgvDonnees.AutoGenerateColumns = true;

            // Désactiver le style Windows par défaut.
            dgvDonnees.EnableHeadersVisualStyles = false;

            // Définir la hauteur des en-têtes.
            dgvDonnees.ColumnHeadersHeight = 35;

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

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private async void btnDepartements_Click(object sender, EventArgs e)
        {
            try
            {
                // Désactiver le bouton pendant le chargement.
                btnDepartements.Enabled = false;

                // Afficher l'indicateur de chargement.
                prgChargement.Visible = true;
                lblChargement.Text = "Chargement...";

                // Préparer les options du DbContext.
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                // Créer le contexte de base de données.
                using (var db = new ApplicationDbContext(options))
                {
                    // Compter tous les départements.
                    int total = await db.Departements.CountAsync();

                    // Récupérer les 10 000 premiers départements.
                    var departements = await db.Departements
                        .AsNoTracking()
                        .OrderBy(d => d.IdDepartement)
                        .Take(10000)
                        .ToListAsync();

                    // Afficher les départements dans le tableau.
                    dgvDonnees.DataSource = departements;

                    // Afficher le nombre d'enregistrements.
                    lblEnregistrement.Text =
                        $"Enregistrements : {departements.Count} / {total}";

                    lblChargement.Text = "Chargement terminé";
                }
            }
            catch (Exception ex)
            {
                // Afficher le message d'erreur.
                lblChargement.Text = "Erreur";

                MessageBox.Show(ex.Message);
            }
            finally
            {
                // Masquer la barre de chargement.
                prgChargement.Visible = false;

                // Réactiver le bouton.
                btnDepartements.Enabled = true;
            }
        }


        private async void btnEmployes_Click(object sender, EventArgs e)
        {
            try
            {
                // Désactiver le bouton pendant le chargement.
                btnEmployes.Enabled = false;

                // Afficher la barre de chargement.
                prgChargement.Visible = true;
                lblChargement.Text = "Chargement...";

                // Préparer les options du contexte.
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                // Créer le contexte de base de données.
                using (var db = new ApplicationDbContext(options))
                {
                    // Compter tous les employés de la base.
                    int total = await db.Employes.CountAsync();

                    // Récupérer les 10 000 premiers employés.
                    var employes = await db.Employes
                        .AsNoTracking()
                        .OrderBy(e => e.IdEmploye)
                        .Take(10000)
                        .Select(e => new
                        {
                            e.IdEmploye,
                            e.Prenom,
                            e.Nom,
                            e.DateEmbauche,
                            e.DateFinEmploi,
                            e.IdDepartement,
                            e.Salaire
                        })
                        .ToListAsync();

                    // Afficher les employés dans le DataGridView.
                    dgvDonnees.DataSource = employes;

                    // Afficher le nombre d'enregistrements.
                    lblEnregistrement.Text =
                        $"Enregistrements : {employes.Count} / {total}";

                    // Indiquer la fin du chargement.
                    lblChargement.Text = "Chargement terminé";
                }
            }
            catch (Exception ex)
            {
                // Signaler une éventuelle erreur.
                lblChargement.Text = "Erreur";

                MessageBox.Show(
                    ex.Message,
                    "Erreur de chargement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Masquer la barre de chargement.
                prgChargement.Visible = false;

                // Réactiver le bouton.
                btnEmployes.Enabled = true;
            }
        }


        private async void btnProjet_Click(object sender, EventArgs e)
        {
            try
            {
                // Désactiver le bouton pendant le chargement.
                btnProjet.Enabled = false;

                // Afficher la barre de chargement.
                prgChargement.Visible = true;
                lblChargement.Text = "Chargement...";

                // Préparer les options du contexte.
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                // Créer le contexte de base de données.
                using (var db = new ApplicationDbContext(options))
                {
                    // Compter tous les projets.
                    int total = await db.Projets.CountAsync();

                    // Récupérer les 10 000 premiers projets.
                    var projets = await db.Projets
                        .AsNoTracking()
                        .OrderBy(p => p.IdProjet)
                        .Take(10000)
                        .ToListAsync();

                    // Afficher les projets dans le tableau.
                    dgvDonnees.DataSource = projets;

                    // Afficher le nombre d'enregistrements.
                    lblEnregistrement.Text =
                        $"Enregistrements : {projets.Count} / {total}";

                    // Indiquer la fin du chargement.
                    lblChargement.Text = "Chargement terminé";
                }
            }
            catch (Exception ex)
            {
                // Signaler une erreur.
                lblChargement.Text = "Erreur";

                MessageBox.Show(
                    ex.Message,
                    "Erreur de chargement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Masquer la barre de chargement.
                prgChargement.Visible = false;

                // Réactiver le bouton.
                btnProjet.Enabled = true;
            }
        }


        private async void btnRole_Click(object sender, EventArgs e)
        {
            try
            {
                // Désactiver le bouton pendant le chargement.
                btnRole.Enabled = false;

                // Afficher la barre de chargement.
                prgChargement.Visible = true;
                lblChargement.Text = "Chargement...";

                // Préparer les options du contexte.
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                // Créer le contexte de base de données.
                using (var db = new ApplicationDbContext(options))
                {
                    // Compter tous les rôles.
                    int total = await db.Roles.CountAsync();

                    // Récupérer les 10 000 premiers rôles.
                    var roles = await db.Roles
                        .AsNoTracking()
                        .OrderBy(r => r.IdRole)
                        .Take(10000)
                        .ToListAsync();

                    // Afficher les rôles dans le tableau.
                    dgvDonnees.DataSource = roles;

                    // Afficher le nombre d'enregistrements.
                    lblEnregistrement.Text =
                        $"Enregistrements : {roles.Count} / {total}";

                    // Indiquer la fin du chargement.
                    lblChargement.Text = "Chargement terminé";
                }
            }
            catch (Exception ex)
            {
                // Signaler une éventuelle erreur.
                lblChargement.Text = "Erreur";

                MessageBox.Show(
                    ex.Message,
                    "Erreur de chargement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Masquer la barre de chargement.
                prgChargement.Visible = false;

                // Réactiver le bouton.
                btnRole.Enabled = true;
            }
        }


        private async void btnEmployesProjets_Click(object sender, EventArgs e)
        {
            try
            {
                // Désactiver le bouton pendant le chargement.
                btnEmployesProjets.Enabled = false;

                // Afficher la barre de chargement.
                prgChargement.Visible = true;
                lblChargement.Text = "Chargement...";

                // Préparer les options du contexte.
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                // Créer le contexte de base de données.
                using (var db = new ApplicationDbContext(options))
                {
                    // Compter toutes les affectations.
                    int total = await db.EmployesProjets.CountAsync();

                    // Récupérer les 10 000 premières affectations.
                    var employesProjets = await db.EmployesProjets
                        .AsNoTracking()
                        .OrderBy(ep => ep.IdEmploye)
                        .ThenBy(ep => ep.IdProjet)
                        .Take(10000)
                        .Select(ep => new
                        {
                            ep.IdEmploye,
                            ep.IdProjet,
                            ep.IdRole
                        })
                        .ToListAsync();

                    // Afficher les données dans le tableau.
                    dgvDonnees.DataSource = employesProjets;

                    // Afficher le nombre d'enregistrements.
                    lblEnregistrement.Text =
                        $"Enregistrements : {employesProjets.Count} / {total}";

                    // Indiquer la fin du chargement.
                    lblChargement.Text = "Chargement terminé";
                }
            }
            catch (Exception ex)
            {
                // Signaler une éventuelle erreur.
                lblChargement.Text = "Erreur";

                MessageBox.Show(
                    ex.Message,
                    "Erreur de chargement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Masquer la barre de chargement.
                prgChargement.Visible = false;

                // Réactiver le bouton.
                btnEmployesProjets.Enabled = true;
            }
        }

    }
}
