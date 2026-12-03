
using GestionEntreprise.Donnees;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionEntreprise
{
    public partial class Form1 : Form
    {

        //  VARIABLES GLOBALES


        // Nombre maximal d'enregistrements par bloc.
        private const int tailleBloc = 10000;

        // Position du début du bloc actuel.
        private int positionActuelle = 0;

        // Nombre total d'enregistrements.
        private int totalEnregistrements = 0;

        // Empêcher plusieurs chargements simultanés.
        private bool chargementEnCours = false;


        //  CONSTRUCTEUR
   

        public Form1()
        {
            InitializeComponent();

            // Afficher les en-têtes des colonnes.
            dgvDonnees.ColumnHeadersVisible = true;

            // Générer automatiquement les colonnes.
            dgvDonnees.AutoGenerateColumns = true;

            // Désactiver le style Windows par défaut.
            dgvDonnees.EnableHeadersVisualStyles = false;

            // Définir la hauteur des en-têtes.
            dgvDonnees.ColumnHeadersHeight = 35;

            // Empêcher la modification directe des données.
            dgvDonnees.ReadOnly = true;

            // Tester la connexion après l'affichage
            // de la fenêtre principale.
            Shown += async (sender, e) =>
                await TesterConnexionAsync();
        }



        //  TEST DE CONNEXION À POSTGRESQL
 

        private async Task TesterConnexionAsync()
        {
            try
            {
                chargementEnCours = true;

                pnlMenu.Enabled = false;
                // pnlNavigation.Enabled = false;
                // pnlActions.Enabled = false;

                prgChargement.Visible = true;
                lblChargement.Text = "Connexion...";

                // Préparer les options du contexte.
                var options =
                    new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                using (var db = new ApplicationDbContext(options))
                {
                    // Vérifier la connexion sans bloquer la fenêtre.
                    bool connexionReussie =
                        await db.Database.CanConnectAsync();

                    if (connexionReussie)
                    {
                        lblChargement.Text = "Connexion réussie";

                        MessageBox.Show(
                            "Connexion à PostgreSQL réussie !",
                            "Test de connexion",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        lblChargement.Text = "Connexion échouée";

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
                lblChargement.Text = "Erreur";

                MessageBox.Show(
                    "Erreur de connexion :\n\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                prgChargement.Visible = false;

                pnlMenu.Enabled = true;
                //  pnlNavigation.Enabled = true;
                //  pnlActions.Enabled = true;

                chargementEnCours = false;
            }
        }


        //  MÉTHODE COMMUNE DE CHARGEMENT
    

        private async Task ChargerDonneesAsync<T>(
            Func<ApplicationDbContext, IQueryable<T>> creerRequete)
        {
            // Empêcher plusieurs chargements simultanés.
            if (chargementEnCours)
                return;

            try
            {
                chargementEnCours = true;

                // Désactiver les commandes.
                pnlMenu.Enabled = false;
                // pnlNavigation.Enabled = false;
                // pnlActions.Enabled = false;

                // Afficher l'indicateur de chargement.
                prgChargement.Visible = true;
                lblChargement.Text = "Chargement...";

                // Préparer les options du contexte.
                var options =
                    new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                using (var db = new ApplicationDbContext(options))
                {
                    // Construire la requête reçue du bouton.
                    var requete = creerRequete(db);

                    // Compter les enregistrements.
                    int total = await requete.CountAsync();

                    // Récupérer le bloc actuel.
                    var donnees = await requete
                        .Skip(positionActuelle)
                        .Take(tailleBloc)
                        .ToListAsync();

                    // Mémoriser le nombre total.
                    totalEnregistrements = total;

                    // Réinitialiser les anciennes colonnes.
                    dgvDonnees.DataSource = null;
                    dgvDonnees.Columns.Clear();

                    // Générer les nouvelles colonnes.
                    dgvDonnees.AutoGenerateColumns = true;

                    // Afficher les données récupérées.
                    dgvDonnees.DataSource = donnees;

                    // Afficher le nombre d'enregistrements.
                    lblEnregistrement.Text =
                        $"Enregistrements : {donnees.Count} / {totalEnregistrements}";

                    lblChargement.Text = "Chargement terminé";
                }
            }
            catch (Exception ex)
            {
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

                // Réactiver les commandes.
                pnlMenu.Enabled = true;
                // pnlNavigation.Enabled = true;
                // pnlActions.Enabled = true;

                chargementEnCours = false;
            }
        }


    
        //  TABLE DÉPARTEMENTS
       

        private async void btnDepartements_Click(
            object sender, EventArgs e)
        {
            // Revenir au premier bloc.
            positionActuelle = 0;

            // Transmettre la requête à la méthode commune.
            await ChargerDonneesAsync(db => db.Departements
                .AsNoTracking()
                .OrderBy(d => d.IdDepartement));
        }



        //  TABLE EMPLOYÉS


        private async void btnEmployes_Click(
            object sender, EventArgs e)
        {
            positionActuelle = 0;

            await ChargerDonneesAsync(db => db.Employes
                .AsNoTracking()
                .OrderBy(e => e.IdEmploye)
                .Select(e => new
                {
                    e.IdEmploye,
                    e.Prenom,
                    e.Nom,
                    e.DateEmbauche,
                    e.DateFinEmploi,
                    e.IdDepartement,
                    e.Salaire
                }));
        }


      
        //  TABLE PROJETS
    

        private async void btnProjet_Click(
            object sender, EventArgs e)
        {
            positionActuelle = 0;

            await ChargerDonneesAsync(db => db.Projets
                .AsNoTracking()
                .OrderBy(p => p.IdProjet));
        }


        //  TABLE RÔLES
    

        private async void btnRole_Click(
            object sender, EventArgs e)
        {
            positionActuelle = 0;

            await ChargerDonneesAsync(db => db.Roles
                .AsNoTracking()
                .OrderBy(r => r.IdRole));
        }

        //  TABLE EMPLOYÉS-PROJETS
     

        private async void btnEmployesProjets_Click(
            object sender, EventArgs e)
        {
            positionActuelle = 0;

            await ChargerDonneesAsync(db => db.EmployesProjets
                .AsNoTracking()
                .OrderBy(ep => ep.IdEmploye)
                .ThenBy(ep => ep.IdProjet)
                .Select(ep => new
                {
                    ep.IdEmploye,
                    ep.IdProjet,
                    ep.IdRole
                }));
        }


        //  RELATION EMPLOYÉS / DÉPARTEMENTS


        private async void btnEmployesDepartements_Click_1(
            object sender, EventArgs e)
        {
            positionActuelle = 0;

            await ChargerDonneesAsync(db => db.Employes
                .AsNoTracking()
                .OrderBy(e => e.IdEmploye)
                .Select(e => new
                {
                    e.IdEmploye,
                    e.Prenom,
                    e.Nom,
                    e.DateEmbauche,
                    e.DateFinEmploi,
                    e.Salaire,

                    // Afficher le nom du département.
                    Departement = e.Departement != null
                        ? e.Departement.NomDepartement
                        : "Sans département"
                }));
        }


  
        //  RELATION EMPLOYÉS / PROJETS
       

        private async void btnRelationEmployesProjets_Click_1(
            object sender, EventArgs e)
        {
            positionActuelle = 0;

            await ChargerDonneesAsync(db => db.EmployesProjets
                .AsNoTracking()
                .OrderBy(ep => ep.IdEmploye)
                .ThenBy(ep => ep.IdProjet)
                .Select(ep => new
                {
                    ep.IdEmploye,

                    // Informations sur l'employé.
                    Prenom = ep.Employe.Prenom,
                    Nom = ep.Employe.Nom,

                    // Informations sur le projet.
                    ep.IdProjet,
                    Projet = ep.Projet.NomProjet,

                    // Rôle de l'employé dans le projet.
                    Role = ep.Role.NomRole
                }));
        }

        // Ancien événement conservé pour le Designer.
        private void btnRelationEmployesProjets_Click(
            object sender, EventArgs e)
        {
            btnRelationEmployesProjets_Click_1(sender, e);
        }


        // RELATION PROJETS / RÔLES
    

        private async void btnRelationProjetsRoles_Click_1(
            object sender, EventArgs e)
        {
            positionActuelle = 0;

            await ChargerDonneesAsync(db => db.EmployesProjets
                .AsNoTracking()

                // Regrouper par projet et par rôle.
                .GroupBy(ep => new
                {
                    ep.IdProjet,
                    ep.Projet.NomProjet,
                    ep.IdRole,
                    ep.Role.NomRole
                })

                // Construire le résultat.
                .Select(g => new
                {
                    g.Key.IdProjet,
                    g.Key.NomProjet,
                    g.Key.IdRole,
                    g.Key.NomRole,

                    // Compter les employés du groupe.
                    NombreEmployes = g.Count()
                })

                // Trier les résultats.
                .OrderBy(p => p.IdProjet)
                .ThenBy(p => p.IdRole));
        }


    
        //  AUTRES ÉVÉNEMENTS DU DESIGNER
    


        private void btnPremierBloc_Click(object sender, EventArgs e)
        {

        }

        private void btnBlocPrecedent_Click(object sender, EventArgs e)
        {

        }
    }
}
