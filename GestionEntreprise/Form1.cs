
using GestionEntreprise.Donnees;
using GestionEntreprise.Models;
using Microsoft.EntityFrameworkCore;
using GestionEntreprise.Validations;

namespace GestionEntreprise
{
    public partial class Form1 : Form
    {

        //  VARIABLES GLOBALES

        // Mémoriser la dernière position chargée avec succès.
        private int dernierePositionValide = 0;

        // Indiquer si le dernier chargement a réussi.
        private bool chargementReussi = false;

        // Mémorise le nom de la table actuellement sélectionnée.
        private string tableActuelle = "";

        // Contient les nouveaux départements non encore enregistrés.
        private List<Departement> departementsAjoutes = new List<Departement>();

        // Liste des nouveaux employés en attente d'enregistrement.
        private List<Employe> employesAjoutes = new List<Employe>();

        // Liste des nouveaux projets en attente d'enregistrement.
        private List<Projet> projetsAjoutes = new List<Projet>();

        // Liste des nouveaux rôles en attente d'enregistrement.
        private List<Role> rolesAjoutes = new List<Role>();

        // Liste des associations en attente d'enregistrement.
        private List<EmployeProjet> employesProjetsAjoutes = new List<EmployeProjet>();

        // Liste des départements modifiés.
        private List<Departement> departementsModifies = new List<Departement>();

        // Liste des employés modifiés.
        private List<Employe> employesModifies = new List<Employe>();

        // Liste des projets modifiés.
        private List<Projet> projetsModifies = new List<Projet>();

        // Liste des rôles modifiés.
        private List<Role> rolesModifies = new List<Role>();

        // Liste des associations modifiées.
        private List<EmployeProjet> employesProjetsModifies = new List<EmployeProjet>();

        // LISTES DES SUPPRESSIONS EN ATTENTE

        // Départements à supprimer.
        private List<Departement> departementsSupprimes = new List<Departement>();

        // Employés à supprimer.
        private List<Employe> employesSupprimes = new List<Employe>();

        // Projets à supprimer.
        private List<Projet> projetsSupprimes = new List<Projet>();

        // Rôles à supprimer.
        private List<Role> rolesSupprimes = new List<Role>();

        // Associations à supprimer.
        private List<EmployeProjet> employesProjetsSupprimes = new List<EmployeProjet>();

        // Nombre maximal d'enregistrements par bloc.
        private const int tailleBloc = 10000;

        // Position du début du bloc actuel.
        private int positionActuelle = 0;

        // Nombre total d'enregistrements.
        private int totalEnregistrements = 0;

        // Empêcher plusieurs chargements simultanés.
        private bool chargementEnCours = false;

        // Délégué permettant de mémoriser la méthode
        // de rechargement de la table sélectionnée.
        // Il évite de répéter la logique de chargement
        // dans chaque bouton de navigation.
        private Func<Task>? rechargerDonnees;

        //  CONSTRUCTEUR
public Form1()
        {
            InitializeComponent();

            // Configuration du redimensionnement.
            pnlMenu.Dock = DockStyle.Left;
            panel1.Dock = DockStyle.Top;
            panel2.Dock = DockStyle.Bottom;
            dgvDonnees.Dock = DockStyle.Fill;

            // Corriger l'ordre des composants.
            Controls.SetChildIndex(dgvDonnees, 0);
            Controls.SetChildIndex(panel2, 1);
            Controls.SetChildIndex(panel1, 2);
            Controls.SetChildIndex(pnlMenu, 3);

            // Afficher les en-têtes des colonnes.
            dgvDonnees.ColumnHeadersVisible = true;

            // Empêcher le redimensionnement des en-têtes.
            dgvDonnees.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Définir la hauteur des en-têtes.
            dgvDonnees.ColumnHeadersHeight = 35;

            // Ajuster automatiquement la largeur des colonnes.
            dgvDonnees.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Générer automatiquement les colonnes.
            dgvDonnees.AutoGenerateColumns = true;

            // Désactiver le style Windows par défaut.
            dgvDonnees.EnableHeadersVisualStyles = false;

            // Couleur des lignes normales.
            dgvDonnees.RowsDefaultCellStyle.BackColor = Color.White;
            dgvDonnees.RowsDefaultCellStyle.ForeColor = Color.Black;

            // Couleur des lignes alternées.
            dgvDonnees.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvDonnees.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

            // Couleur de la ligne sélectionnée.
            dgvDonnees.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dgvDonnees.DefaultCellStyle.SelectionForeColor = Color.White;

            // Couleur des en-têtes.
            dgvDonnees.ColumnHeadersDefaultCellStyle.BackColor = Color.MidnightBlue;
            dgvDonnees.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            // Couleur des bordures.
            dgvDonnees.GridColor = Color.LightGray;

            // Couleur de l'arrière-plan du tableau.
            dgvDonnees.BackgroundColor = Color.White;

            // Empêcher la modification directe des données.
            dgvDonnees.ReadOnly = true;

            // Tester la connexion après l'affichage
            // de la fenêtre principale.
            Shown += async (sender, e) =>
                await TesterConnexionAsync();

            // Vérifier les modifications avant la fermeture.
            FormClosing += Form1_FormClosing;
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
        private async Task ChargerDonneesAsync<T>( Func<ApplicationDbContext, IQueryable<T>> creerRequete)
        {
            // Empêcher plusieurs chargements simultanés.
            if (chargementEnCours)
                return;

            // Vérifier si des modifications sont en attente.
            if (!VerifierModificationsEnAttente())
            {
                // Restaurer la dernière position valide.
                positionActuelle = dernierePositionValide;

                // Indiquer que le chargement n'a pas été effectué.
                chargementReussi = false;

                return;
            }
            // Considérer le chargement comme non réussi
            // tant que les données ne sont pas complètement chargées.
            chargementReussi = false;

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

                    // Masque la propriété de navigation des employés.
                    if (typeof(T) == typeof(Employe))
                    {
                        if (dgvDonnees.Columns["Departement"] is DataGridViewColumn colonneDepartement)
                        {
                            colonneDepartement.Visible = false;
                        }
                    }

                    // Masque les propriétés de navigation des associations.
                    if (typeof(T) == typeof(EmployeProjet))
                    {
                        if (dgvDonnees.Columns["Employe"] is DataGridViewColumn colonneEmploye)
                        {
                            colonneEmploye.Visible = false;
                        }

                        if (dgvDonnees.Columns["Projet"] is DataGridViewColumn colonneProjet)
                        {
                            colonneProjet.Visible = false;
                        }

                        if (dgvDonnees.Columns["Role"] is DataGridViewColumn colonneRole)
                        {
                            colonneRole.Visible = false;
                        }
                    }

                    // Calculer la position du premier enregistrement affiché.
                    int debut = donnees.Count == 0 ? 0 : positionActuelle + 1;

                    // Calculer la position du dernier enregistrement affiché.
                    int fin = donnees.Count == 0 ? 0 : positionActuelle + donnees.Count;

                    // Calculer le numéro du bloc actuel.
                    int blocActuel = donnees.Count == 0 ? 0 : (positionActuelle / tailleBloc) + 1;

                    // Calculer le nombre total de blocs.
                    int totalBlocs = (int)Math.Ceiling(
                        (double)totalEnregistrements / tailleBloc);

                    // Afficher les informations de navigation.
                    lblEnregistrement.Text =
                        $"Enregistrements : {debut} à {fin} / {totalEnregistrements}" +
                        $" | Bloc : {blocActuel}/{totalBlocs}";

                    lblChargement.Text = "Chargement terminé";


                    // Mémoriser la requête chargée avec succès.
                    rechargerDonnees = () => ChargerDonneesAsync(creerRequete);

                    // Sauvegarder la dernière position valide.
                    dernierePositionValide = positionActuelle;

                    // Confirmer que le chargement a réussi.
                    chargementReussi = true;
                }
            }
            catch (Exception ex)
            {
                // Restaurer la dernière position valide.
                positionActuelle = dernierePositionValide;

                // Indiquer que le chargement a échoué.
                chargementReussi = false;

                // Afficher l'état du chargement.
                lblChargement.Text = "Erreur de chargement";

                // Afficher les détails de l'erreur.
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
        private async void btnDepartements_Click( object sender, EventArgs e)
        {
            //mettre en surbrillance le bouton sélectionné
            ColorerBouton(btnDepartements);
            // Revenir au premier bloc.
            positionActuelle = 0;

            // Transmettre la requête à la méthode commune.
            await ChargerDonneesAsync(db => db.Departements
                .AsNoTracking()
                .OrderBy(d => d.IdDepartement));
            // Mémorise la table si le chargement a réussi.
            if (chargementReussi)
            {
                tableActuelle = "departements";
            }
        }
        //  TABLE EMPLOYÉS
        private async void btnEmployes_Click(object sender, EventArgs e)
        {
            //mettre en surbrillance le bouton sélectionné
            ColorerBouton(btnEmployes);

            // Empêche un nouveau chargement pendant une opération.
            if (chargementEnCours)
                return;

            // Revient au premier bloc.
            positionActuelle = 0;

            // Charge les employés depuis PostgreSQL.
            await ChargerDonneesAsync(db => db.Employes
                .AsNoTracking()
                .OrderBy(e => e.IdEmploye));

            // Mémorise la table si le chargement a réussi.
            if (chargementReussi)
            {
                tableActuelle = "employes";

                // Masque la propriété de navigation Departement.
                if (dgvDonnees.Columns.Contains("Departement"))
                {
                    dgvDonnees.Columns["Departement"].Visible = false;
                }
            }
        }

        //  TABLE PROJETS
        private async void btnProjet_Click(object sender, EventArgs e)
        {
            //mettre en surbrillance le bouton sélectionné
            ColorerBouton(btnProjet);

            // Empêche plusieurs chargements simultanés.
            if (chargementEnCours)
                return;

            // Revient au premier bloc.
            positionActuelle = 0;

            // Charge les projets par ordre d'identifiant.
            await ChargerDonneesAsync(db => db.Projets
                .AsNoTracking()
                .OrderBy(p => p.IdProjet));

            // Mémorise la table si le chargement a réussi.
            if (chargementReussi)
            {
                tableActuelle = "projets";
            }
        }
        //  TABLE ROLE
        private async void btnRole_Click(object sender, EventArgs e)
        {
            //mettre en surbrillance le bouton sélectionné
            ColorerBouton(btnRole);

            // Empêche plusieurs chargements simultanés.
            if (chargementEnCours)
                return;

            // Revient au premier bloc.
            positionActuelle = 0;

            // Charge les rôles depuis PostgreSQL.
            await ChargerDonneesAsync(db => db.Roles
                .AsNoTracking()
                .OrderBy(r => r.IdRole));

            // Mémorise la table si le chargement a réussi.
            if (chargementReussi)
            {
                tableActuelle = "roles";
            }
        }

        //  TABLE EMPLOYÉS-PROJETS
        private void btnEmployesProjets_Click( object sender, EventArgs e)
        {
            btnEmployesProjets_Click_1(sender, e);
        }
        //  RELATION EMPLOYÉS / DÉPARTEMENTS
        private async void btnEmployesProjets_Click_1(object sender, EventArgs e)
        {
            //mettre en surbrillance le bouton sélectionné
            ColorerBouton(btnEmployesProjets);
            // Empêche plusieurs chargements simultanés.
            if (chargementEnCours)
                return;

            // Revient au premier bloc.
            positionActuelle = 0;

            // Charge les associations depuis PostgreSQL.
            await ChargerDonneesAsync(db => db.EmployesProjets
                .AsNoTracking()
                .OrderBy(ep => ep.IdEmploye)
                .ThenBy(ep => ep.IdProjet));

            // Mémorise la table si le chargement a réussi.
            if (chargementReussi)
            {
                tableActuelle = "employes_projets";

                // Masque les propriétés de navigation.
                if (dgvDonnees.Columns.Contains("Employe"))
                    dgvDonnees.Columns["Employe"].Visible = false;

                if (dgvDonnees.Columns.Contains("Projet"))
                    dgvDonnees.Columns["Projet"].Visible = false;

                if (dgvDonnees.Columns.Contains("Role"))
                    dgvDonnees.Columns["Role"].Visible = false;
            }
        }
        //  RELATION EMPLOYÉS / PROJETS
        private async void btnRelationEmployesProjets_Click_1(object sender, EventArgs e)
        {
            //mettre en surbrillance le bouton sélectionné
            ColorerBouton(btnRelationEmployesProjets);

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

        // RELATION PROJETS / RÔLES
        private async void btnRelationProjetsRoles_Click_1(object sender, EventArgs e)
        {
            //mettre en surbrillance le bouton sélectionné
            ColorerBouton(btnRelationProjetsRoles);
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

        // RELATION EMPLOYÉS / DÉPARTEMENTS
        private async void btnEmployesDepartements_Click_1(object sender, EventArgs e)
        {
            //mettre en surbrillance le bouton sélectionné
            ColorerBouton(btnEmployesDepartements);

            // Empêche plusieurs chargements simultanés.
            if (chargementEnCours)
                return;

            // Revient au premier bloc.
            positionActuelle = 0;

            // Charge la relation Employés-Départements.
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

                    Departement = e.Departement != null
                        ? e.Departement.NomDepartement
                        : "Sans département"
                }));

            // Indique qu'une relation est affichée.
            if (chargementReussi)
            {
                tableActuelle = "relation_employes_departements";
            }
        }

        //  AUTRES ÉVÉNEMENTS DU DESIGNER
        // Méthode permettant de sélectionner un enregistrement
        // dans le tableau à partir de son index.
        private void SelectionnerEnregistrement(int index)
        {
            // Vérifier que l'index correspond à une ligne existante.
            if (index < 0 || index >= dgvDonnees.Rows.Count)
                return;

            // Désélectionner les anciennes lignes.
            dgvDonnees.ClearSelection();

            // Définir la cellule active.
            dgvDonnees.CurrentCell = dgvDonnees.Rows[index].Cells[0];

            // Sélectionner la ligne demandée.
            dgvDonnees.Rows[index].Selected = true;

            // Faire défiler le tableau jusqu'à la ligne sélectionnée.
            dgvDonnees.FirstDisplayedScrollingRowIndex = index;
        }

        private async void btnPremierBloc_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une table ou une relation est sélectionnée
            // et qu'aucun chargement n'est en cours.
            if (rechargerDonnees == null || chargementEnCours)
                return;

            // Revenir à la position du premier bloc.
            positionActuelle = 0;

            // Recharger les données du premier bloc.
            await rechargerDonnees();
        }

        private async void btnBlocPrecedent_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une table ou une relation est sélectionnée
            // et qu'aucun chargement n'est en cours.
            if (rechargerDonnees == null || chargementEnCours)
                return;

            // Vérifier que nous ne sommes pas au premier bloc.
            if (positionActuelle > 0)
            {
                // Reculer de 10 000 enregistrements
                // sans dépasser la position minimale de 0.
                positionActuelle = Math.Max(0, positionActuelle - tailleBloc);

                // Recharger les données du bloc précédent.
                await rechargerDonnees();
            }
        }

        private async void btnPrecedent_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une table ou une relation est sélectionnée
            // et qu'aucun chargement n'est en cours.
            if (rechargerDonnees == null || chargementEnCours)
                return;

            // Vérifier qu'un enregistrement est sélectionné.
            if (dgvDonnees.CurrentRow == null)
                return;

            // Récupérer l'index de l'enregistrement actuel.
            int index = dgvDonnees.CurrentRow.Index;

            // Vérifier qu'il existe un enregistrement précédent
            // dans le bloc actuel.
            if (index > 0)
            {
                // Reculer d'un seul enregistrement.
                SelectionnerEnregistrement(index - 1);
            }
            else if (positionActuelle > 0)
            {
                // Revenir au bloc précédent.
                positionActuelle = Math.Max(0, positionActuelle - tailleBloc);

                // Recharger les données du bloc précédent.
                await rechargerDonnees();

                // Sélectionner la dernière ligne uniquement
                // si le chargement a réussi.
                if (chargementReussi)
                {
                    SelectionnerEnregistrement(dgvDonnees.Rows.Count - 1);
                }
            }
        }

        private async void btnSuivant_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une table ou une relation est sélectionnée
            // et qu'aucun chargement n'est en cours.
            if (rechargerDonnees == null || chargementEnCours)
                return;

            // Vérifier qu'un enregistrement est sélectionné.
            if (dgvDonnees.CurrentRow == null)
                return;

            // Récupérer l'index de l'enregistrement actuel.
            int index = dgvDonnees.CurrentRow.Index;

            // Vérifier qu'il existe un enregistrement suivant
            // dans le bloc actuel.
            if (index < dgvDonnees.Rows.Count - 1)
            {
                // Avancer d'un seul enregistrement.
                SelectionnerEnregistrement(index + 1);
            }
            else if (positionActuelle + tailleBloc < totalEnregistrements)
            {
                // Avancer vers le bloc suivant.
                positionActuelle += tailleBloc;

                // Recharger les données du bloc suivant.
                // Recharger les données du bloc suivant.
                await rechargerDonnees();

                // Sélectionner la première ligne uniquement
                // si le chargement a réussi.
                if (chargementReussi)
                {
                    SelectionnerEnregistrement(0);
                }
            }
        }

        private async void btnBlocSuivant_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une table ou une relation est sélectionnée
            // et qu'aucun chargement n'est en cours.
            if (rechargerDonnees == null || chargementEnCours)
                return;

            // Vérifier qu'il existe un bloc suivant.
            if (positionActuelle + tailleBloc < totalEnregistrements)
            {
                // Avancer de 10 000 enregistrements.
                positionActuelle += tailleBloc;

                // Recharger les données du bloc suivant.
                await rechargerDonnees();
            }
        }

        private async void btnDernierBloc_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une table ou une relation est sélectionnée
            // et qu'aucun chargement n'est en cours.
            if (rechargerDonnees == null || chargementEnCours)
                return;

            // Vérifier que la table contient des enregistrements.
            if (totalEnregistrements > 0)
            {
                // Calculer la position du dernier bloc.
                positionActuelle =
                    ((totalEnregistrements - 1) / tailleBloc) * tailleBloc;

                // Recharger les données du dernier bloc.
                await rechargerDonnees();
            }
        }

        private async void btnAjouter_Click(object sender, EventArgs e)
        {
            // Empêche l'ajout pendant le chargement des données.
            if (chargementEnCours)
            {
                return;
            }


            // ==========================================
            // AJOUT D'UNE ASSOCIATION EMPLOYÉ-PROJET
            // ==========================================

            if (tableActuelle == "employes_projets" &&
                dgvDonnees.DataSource is List<EmployeProjet>)
            {
                // Ouvre le formulaire de saisie.
                using (FormSaisie formulaire =
                    new FormSaisie("employes_projets"))
                {
                    // Vérifie si le formulaire a été validé.
                    if (formulaire.ShowDialog(this) == DialogResult.OK)
                    {
                        // Récupère la nouvelle association.
                        EmployeProjet nouvelleAssociation =
                            formulaire.RecupererEmployeProjet();

                        try
                        {
                            // Active l'indicateur de chargement.
                            chargementEnCours = true;
                            pnlMenu.Enabled = false;
                            prgChargement.Visible = true;
                            lblChargement.Text = "Vérification...";

                            // Vérifie si l'association existe déjà.
                            if (await EmployeProjetExisteAsync(
                                nouvelleAssociation.IdEmploye,
                                nouvelleAssociation.IdProjet))
                            {
                                MessageBox.Show(
                                    "Cet employé est déjà associé à ce projet.",
                                    "Doublon détecté",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // Vérifie si l'association existe dans la liste temporaire.
                            if (employesProjetsAjoutes.Any(ep =>
                                ep.IdEmploye == nouvelleAssociation.IdEmploye &&
                                ep.IdProjet == nouvelleAssociation.IdProjet))
                            {
                                MessageBox.Show(
                                    "Cette association est déjà en attente d'enregistrement.",
                                    "Doublon détecté",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // Ajoute l'association dans la liste temporaire.
                            employesProjetsAjoutes.Add(nouvelleAssociation);

                            // Actualise le tableau des associations.
                            AfficherEmployesProjetsAjoutes();

                            // Informe l'utilisateur.
                            MessageBox.Show(
                                "Association ajoutée temporairement.",
                                "Ajout réussi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                        catch (Exception ex)
                        {
                            // Affiche les erreurs rencontrées.
                            MessageBox.Show(
                                ex.Message,
                                "Erreur de vérification",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                        }
                        finally
                        {
                            // Rétablit l'état normal de l'interface.
                            chargementEnCours = false;
                            pnlMenu.Enabled = true;
                            prgChargement.Visible = false;

                            // Affiche le nombre d'associations en attente.
                            lblChargement.Text = "Ajouts en attente : " +
                                employesProjetsAjoutes.Count;
                        }
                    }
                }

                // Empêche l'exécution du code des autres tables.
                return;
            }


            // ==========================================
            // AJOUT D'UN RÔLE
            // ==========================================

            if (tableActuelle == "roles" &&
                dgvDonnees.DataSource is List<Role>)
            {
                // Ouvre le formulaire de saisie.
                using (FormSaisie formulaire = new FormSaisie("roles"))
                {
                    // Vérifie si le formulaire a été validé.
                    if (formulaire.ShowDialog(this) == DialogResult.OK)
                    {
                        // Récupère le rôle saisi.
                        Role nouveauRole = formulaire.RecupererRole();

                        try
                        {
                            // Active l'indicateur de chargement.
                            chargementEnCours = true;
                            pnlMenu.Enabled = false;
                            prgChargement.Visible = true;
                            lblChargement.Text = "Vérification...";

                            // Vérifie si le rôle existe déjà.
                            if (await RoleExisteAsync(nouveauRole.NomRole))
                            {
                                MessageBox.Show(
                                    "Ce rôle existe déjà.",
                                    "Doublon détecté",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // Vérifie si le rôle existe déjà dans la liste temporaire.
                            if (rolesAjoutes.Any(r => r.NomRole.Equals(
                                nouveauRole.NomRole,
                                StringComparison.OrdinalIgnoreCase)))
                            {
                                MessageBox.Show(
                                    "Ce rôle est déjà en attente d'enregistrement.",
                                    "Doublon détecté",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // Ajoute le nouveau rôle dans la liste temporaire.
                            rolesAjoutes.Add(nouveauRole);

                            // Actualise le tableau des rôles.
                            AfficherRolesAjoutes();

                            // Informe l'utilisateur.
                            MessageBox.Show(
                                "Rôle ajouté temporairement.",
                                "Ajout réussi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                        catch (Exception ex)
                        {
                            // Affiche les erreurs rencontrées.
                            MessageBox.Show(
                                ex.Message,
                                "Erreur de vérification",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                        }
                        finally
                        {
                            // Rétablit l'état normal de l'interface.
                            chargementEnCours = false;
                            pnlMenu.Enabled = true;
                            prgChargement.Visible = false;

                            // Affiche le nombre de rôles en attente.
                            lblChargement.Text = "Ajouts en attente : " + rolesAjoutes.Count;
                        }
                    }
                }

                return;
            }

            // ==========================================
            // AJOUT D'UN PROJET
            // ==========================================

            if (tableActuelle == "projets" &&
                dgvDonnees.DataSource is List<Projet>)
            {
                // Ouvre le formulaire de saisie des projets.
                using (FormSaisie formulaire = new FormSaisie("projets"))
                {
                    // Vérifie si l'utilisateur a validé le formulaire.
                    if (formulaire.ShowDialog(this) == DialogResult.OK)
                    {
                        // Récupère les informations du projet.
                        Projet nouveauProjet = formulaire.RecupererProjet();

                        try
                        {
                            // Indique qu'une vérification est en cours.
                            chargementEnCours = true;
                            pnlMenu.Enabled = false;
                            prgChargement.Visible = true;
                            lblChargement.Text = "Vérification...";

                            // Vérifie si le projet existe déjà.
                            if (await ProjetExisteAsync(nouveauProjet.NomProjet))
                            {
                                MessageBox.Show(
                                    "Ce projet existe déjà.",
                                    "Doublon détecté",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // Vérifie si le projet existe déjà dans la liste temporaire.
                            if (projetsAjoutes.Any(p =>
                                p.NomProjet.Equals(nouveauProjet.NomProjet,
                                    StringComparison.OrdinalIgnoreCase)))
                            {
                                MessageBox.Show(
                                    "Ce projet est déjà en attente d'enregistrement.",
                                    "Doublon détecté",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // Ajoute le projet dans la liste temporaire.
                            projetsAjoutes.Add(nouveauProjet);

                            // Actualise l'affichage du DataGridView.
                            AfficherProjetsAjoutes();

                            // Informe l'utilisateur.
                            MessageBox.Show(
                                "Projet ajouté temporairement.",
                                "Ajout réussi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                        catch (Exception ex)
                        {
                            // Affiche une éventuelle erreur.
                            MessageBox.Show(
                                ex.Message,
                                "Erreur de vérification",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                        }
                        finally
                        {
                            // Rétablit le fonctionnement normal de l'interface.
                            chargementEnCours = false;
                            pnlMenu.Enabled = true;
                            prgChargement.Visible = false;
                            // Affiche le nombre de projets en attente.
                            lblChargement.Text = "Ajouts en attente : " + projetsAjoutes.Count;
                        }
                    }
                }

                // Empêche l'exécution du code des autres tables.
                return;
            }
            // AJOUT D'UN EMPLOYÉ

            if (tableActuelle == "employes" &&
                dgvDonnees.DataSource is List<Employe>)
            {
                // Ouvre le formulaire de saisie des employés.
                using (FormSaisie formulaire = new FormSaisie("employes"))
                {
                    // Vérifie si l'utilisateur a validé le formulaire.
                    if (formulaire.ShowDialog(this) == DialogResult.OK)
                    {
                        // Récupère les informations de l'employé.
                        Employe nouvelEmploye = formulaire.RecupererEmploye();

                        try
                        {
                            // Indique qu'une vérification est en cours.
                            chargementEnCours = true;
                            pnlMenu.Enabled = false;
                            prgChargement.Visible = true;
                            lblChargement.Text = "Vérification...";

                            // Vérifie si l'employé existe déjà.
                            if (await EmployeExisteAsync(
                                nouvelEmploye.Prenom,
                                nouvelEmploye.Nom))
                            {
                                MessageBox.Show(
                                    "Cet employé existe déjà.",
                                    "Doublon détecté",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // Vérifie si l'employé existe déjà dans la liste temporaire.
                            if (employesAjoutes.Any(e =>
                                e.Prenom.Equals(nouvelEmploye.Prenom,
                                    StringComparison.OrdinalIgnoreCase) &&
                                e.Nom.Equals(nouvelEmploye.Nom,
                                    StringComparison.OrdinalIgnoreCase)))
                            {
                                MessageBox.Show(
                                    "Cet employé est déjà en attente d'enregistrement.",
                                    "Doublon détecté",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // Ajoute l'employé dans la liste temporaire.
                            employesAjoutes.Add(nouvelEmploye);

                            // Actualise l'affichage du DataGridView.
                            AfficherEmployesAjoutes();

                            // Informe l'utilisateur.
                            MessageBox.Show(
                                "Employé ajouté temporairement.",
                                "Ajout réussi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                        catch (Exception ex)
                        {
                            // Affiche une éventuelle erreur.
                            MessageBox.Show(
                                ex.Message,
                                "Erreur de vérification",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                        }
                        finally
                        {
                            // Rétablit le fonctionnement normal de l'interface.
                            chargementEnCours = false;
                            pnlMenu.Enabled = true;
                            prgChargement.Visible = false;
                            // Affiche le nombre d'employés en attente.
                            lblChargement.Text = "Ajouts en attente : "
                                + employesAjoutes.Count;
                        }
                    }
                }

                // Termine la méthode pour ne pas exécuter
                // le code réservé aux départements.
                return;
            }

            // Vérifie qu'une table est sélectionnée.
            // Vérifie que la table Départements est réellement affichée.
            if (tableActuelle != "departements" ||
                !(dgvDonnees.DataSource is List<Departement>))
            {
                MessageBox.Show(
                    "Veuillez sélectionner la table Départements.",
                    "Ajout impossible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Crée le formulaire en lui transmettant le nom de la table.
            using (FormSaisie formulaire = new FormSaisie(tableActuelle))
            {
                // Ouvre le formulaire et vérifie si la saisie est validée.
                if (formulaire.ShowDialog(this) == DialogResult.OK)
                {
                    // Vérifie la table sélectionnée.
                    if (tableActuelle == "departements")
                    {
                        // Récupère le nom du département saisi.
                        string nom = formulaire.NomDepartement;

                        try
                        {
                            // Empêche les opérations simultanées.
                            chargementEnCours = true;

                            // Désactive le menu des tables.
                            pnlMenu.Enabled = false;

                            // Affiche la barre de chargement.
                            prgChargement.Visible = true;

                            lblChargement.Text = "Vérification...";

                            // Vérifie si le département existe déjà.
                            if (await DepartementExisteAsync(nom))
                            {
                                MessageBox.Show(
                                    "Ce département existe déjà.",
                                    "Doublon détecté",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // Vérifie si le département existe déjà dans la liste temporaire.
                            if (departementsAjoutes.Any(d =>
                                d.NomDepartement.Equals(nom, StringComparison.OrdinalIgnoreCase)))
                            {
                                MessageBox.Show(
                                    "Ce département est déjà en attente d'enregistrement.",
                                    "Doublon détecté",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }

                            // Crée un nouveau département.
                            Departement nouveauDepartement = new Departement
                            {
                                NomDepartement = nom
                            };

                            // Ajoute le département dans la liste temporaire.
                            departementsAjoutes.Add(nouveauDepartement);

                            // Actualise l'affichage des départements.
                            AfficherDepartementsAjoutes();
                        }
                        catch (Exception ex)
                        {
                            // Affiche une erreur si la vérification échoue.
                            MessageBox.Show(
                                ex.Message,
                                "Erreur de vérification",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                        }

                        finally
                        {
                            // Autorise de nouveau les opérations.
                            chargementEnCours = false;

                            // Réactive le menu.
                            pnlMenu.Enabled = true;

                            // Masque la barre de chargement.
                            prgChargement.Visible = false;

                            // Affiche le nombre d'ajouts en attente.
                            lblChargement.Text = "Ajouts en attente : "
                                + departementsAjoutes.Count;
                        }
                    }
                }
            }
        }

        private async Task<bool> DepartementExisteAsync(string nom)
        {
            // Prépare les options de connexion.
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            // Ouvre une connexion à la base de données.
            using (var db = new ApplicationDbContext(options))
            {
                // Vérifie si le nom existe déjà dans la table.
                return await db.Departements.AnyAsync(d =>
                    d.NomDepartement.ToLower() == nom.ToLower());
            }
        }

        private async Task<bool> EmployeExisteAsync(string prenom, string nom)
        {
            // Prépare les options de connexion.
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .Options;

            // Ouvre la connexion à PostgreSQL.
            using (var db = new ApplicationDbContext(options))
            {
                // Vérifie si un employé possède déjà
                // le même prénom et le même nom.
                return await db.Employes.AnyAsync(e =>
                    e.Prenom.ToLower() == prenom.ToLower() &&
                    e.Nom.ToLower() == nom.ToLower());
            }
        }

        private async Task<bool> ProjetExisteAsync(string nom)
        {
            // Prépare les options de connexion.
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .Options;

            // Ouvre le contexte de la base de données.
            using (var db = new ApplicationDbContext(options))
            {
                // Vérifie si un projet possède déjà ce nom.
                return await db.Projets.AnyAsync(p =>
                    p.NomProjet.ToLower() == nom.ToLower());
            }
        }

        // Vérifie si un rôle existe déjà dans PostgreSQL.
        private async Task<bool> RoleExisteAsync(string nom)
        {
            // Prépare les options de connexion.
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            // Ouvre une connexion à la base de données.
            using (var db = new ApplicationDbContext(options))
            {
                // Recherche un rôle portant le même nom.
                // ToLower() permet d'ignorer les majuscules et minuscules.
                return await db.Roles.AnyAsync(
                    r => r.NomRole.ToLower() == nom.ToLower()
                );
            }
        }

        // Vérifie si une association existe déjà dans PostgreSQL.
        private async Task<bool> EmployeProjetExisteAsync(int idEmploye, int idProjet)
        {
            // Prépare les options de connexion.
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                .Options;

            // Ouvre le contexte de la base de données.
            using (var db = new ApplicationDbContext(options))
            {
                // Vérifie la clé primaire composée.
                return await db.EmployesProjets.AnyAsync(
                    ep => ep.IdEmploye == idEmploye &&
                          ep.IdProjet == idProjet
                );
            }
        }

        // Vérifie les doublons lors de la modification d'un département.
        private async Task<bool> DepartementModificationExisteAsync(int idDepartement, string nom)
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            using (var db = new ApplicationDbContext(options))
            {
                return await db.Departements.AnyAsync(d =>
                    d.IdDepartement != idDepartement &&
                    d.NomDepartement.ToLower() == nom.ToLower());
            }
        }

        // Vérifie les doublons lors de la modification d'un employé.
        private async Task<bool> EmployeModificationExisteAsync(int idEmploye, string prenom, string nom)
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            using (var db = new ApplicationDbContext(options))
            {
                return await db.Employes.AnyAsync(e =>
                    e.IdEmploye != idEmploye &&
                    e.Prenom.ToLower() == prenom.ToLower() &&
                    e.Nom.ToLower() == nom.ToLower());
            }
        }

        // Vérifie les doublons lors de la modification d'un projet.
        private async Task<bool> ProjetModificationExisteAsync(
            int idProjet, string nom)
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            using (var db = new ApplicationDbContext(options))
            {
                return await db.Projets.AnyAsync(p =>
                    p.IdProjet != idProjet &&
                    p.NomProjet.ToLower() == nom.ToLower());
            }
        }


        // Vérifie les doublons lors de la modification d'un rôle.
        private async Task<bool> RoleModificationExisteAsync(
            int idRole, string nom)
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            using (var db = new ApplicationDbContext(options))
            {
                return await db.Roles.AnyAsync(r =>
                    r.IdRole != idRole &&
                    r.NomRole.ToLower() == nom.ToLower());
            }
        }
        private void AfficherDepartementsAjoutes()
        {
            // Vérifie que la table Départements est sélectionnée.
            if (tableActuelle != "departements")
            {
                return;
            }

            // Récupère les départements actuellement affichés.
            if (dgvDonnees.DataSource is List<Departement> departements)
            {
                // Crée une nouvelle liste pour l'affichage.
                List<Departement> listeAffichage = departements
                    .Where(d => d.IdDepartement != 0)
                    .ToList();

                // Ajoute les départements en attente.
                listeAffichage.AddRange(departementsAjoutes);

                // Actualise le contenu du DataGridView.
                dgvDonnees.DataSource = null;
                dgvDonnees.DataSource = listeAffichage;

                // Affiche le nombre d'ajouts en attente.
                lblChargement.Text = "Ajouts en attente : "
                    + departementsAjoutes.Count;
            }
        }


        private void AfficherEmployesAjoutes()
        {
            // Vérifie que la table actuelle est celle des employés.
            if (tableActuelle != "employes")
                return;

            // Récupère les employés actuellement affichés.
            if (dgvDonnees.DataSource is List<Employe> employes)
            {
                // Retire les ajouts temporaires déjà affichés.
                List<Employe> listeAffichage = employes
                    .Where(e => !employesAjoutes.Contains(e))
                    .ToList();

                // Ajoute les nouveaux employés au début de la liste.
                listeAffichage.InsertRange(0, employesAjoutes);

                // Respecte la limite de 10 000 enregistrements.
                listeAffichage = listeAffichage
                    .Take(tailleBloc)
                    .ToList();

                // Actualise le contenu du DataGridView.
                dgvDonnees.DataSource = null;
                dgvDonnees.DataSource = listeAffichage;

                // Masque la propriété de navigation Departement.
                if (dgvDonnees.Columns.Contains("Departement"))
                {
                    dgvDonnees.Columns["Departement"].Visible = false;
                }

                // Sélectionne le dernier employé ajouté.
                SelectionnerEnregistrement(
                    Math.Min(employesAjoutes.Count, listeAffichage.Count) - 1);

                // Affiche le nombre d'ajouts en attente.
                lblChargement.Text = "Ajouts en attente : "
                    + employesAjoutes.Count;
            }
        }

        private void AfficherProjetsAjoutes()
        {
            // Vérifie que la table actuelle est celle des projets.
            if (tableActuelle != "projets")
                return;

            // Récupère les projets actuellement affichés.
            if (dgvDonnees.DataSource is List<Projet> projets)
            {
                // Retire les ajouts temporaires déjà affichés.
                List<Projet> listeAffichage = projets
                    .Where(p => !projetsAjoutes.Contains(p))
                    .ToList();

                // Ajoute les nouveaux projets au début de la liste.
                listeAffichage.InsertRange(0, projetsAjoutes);

                // Respecte la limite de 10 000 enregistrements.
                listeAffichage = listeAffichage
                    .Take(tailleBloc)
                    .ToList();

                // Actualise le contenu du DataGridView.
                dgvDonnees.DataSource = null;
                dgvDonnees.DataSource = listeAffichage;

                // Sélectionne le dernier projet ajouté.
                SelectionnerEnregistrement(
                    Math.Min(projetsAjoutes.Count, listeAffichage.Count) - 1);

                // Affiche le nombre de projets en attente.
                lblChargement.Text = "Ajouts en attente : "
                    + projetsAjoutes.Count;
            }
        }

        // Affiche les rôles ajoutés temporairement.
        private void AfficherRolesAjoutes()
        {
            // Vérifie que la table actuelle est celle des rôles.
            if (tableActuelle != "roles")
                return;

            // Récupère les rôles actuellement affichés.
            if (dgvDonnees.DataSource is List<Role> roles)
            {
                // Retire les rôles temporaires déjà affichés.
                List<Role> listeAffichage = roles
                    .Where(r => !rolesAjoutes.Contains(r))
                    .ToList();

                // Place les nouveaux rôles au début du tableau.
                listeAffichage.InsertRange(0, rolesAjoutes);

                // Respecte la limite de 10 000 enregistrements.
                listeAffichage = listeAffichage
                    .Take(tailleBloc)
                    .ToList();

                // Actualise le DataGridView.
                dgvDonnees.DataSource = null;
                dgvDonnees.DataSource = listeAffichage;

                // Sélectionne le dernier rôle ajouté.
                SelectionnerEnregistrement(
                    Math.Min(rolesAjoutes.Count, listeAffichage.Count) - 1
                );

                // Affiche le nombre de rôles en attente.
                lblChargement.Text = "Ajouts en attente : " + rolesAjoutes.Count;
            }
        }

        // Affiche les associations ajoutées temporairement.
        private void AfficherEmployesProjetsAjoutes()
        {
            // Vérifie que la bonne table est sélectionnée.
            if (tableActuelle != "employes_projets")
                return;

            // Récupère les associations actuellement affichées.
            if (dgvDonnees.DataSource is List<EmployeProjet> associations)
            {
                // Retire les associations temporaires déjà affichées.
                List<EmployeProjet> listeAffichage = associations
                    .Where(ep => !employesProjetsAjoutes.Contains(ep))
                    .ToList();

                // Place les nouvelles associations au début du tableau.
                listeAffichage.InsertRange(0, employesProjetsAjoutes);

                // Respecte la limite de 10 000 enregistrements.
                listeAffichage = listeAffichage
                    .Take(tailleBloc)
                    .ToList();

                // Actualise le DataGridView.
                dgvDonnees.DataSource = null;
                dgvDonnees.DataSource = listeAffichage;

                // Masque les propriétés de navigation.
                if (dgvDonnees.Columns.Contains("Employe"))
                    dgvDonnees.Columns["Employe"].Visible = false;

                if (dgvDonnees.Columns.Contains("Projet"))
                    dgvDonnees.Columns["Projet"].Visible = false;

                if (dgvDonnees.Columns.Contains("Role"))
                    dgvDonnees.Columns["Role"].Visible = false;

                // Sélectionne la dernière association ajoutée.
                SelectionnerEnregistrement(
                    Math.Min(employesProjetsAjoutes.Count,
                             listeAffichage.Count) - 1
                );

                // Affiche le nombre d'associations en attente.
                lblChargement.Text = "Ajouts en attente : " +
                    employesProjetsAjoutes.Count;
            }
        }

        // VÉRIFICATION DES OPÉRATIONS EN ATTENTE
        private bool OperationsEnAttente()
        {
            return

                // Vérifie les ajouts.
                departementsAjoutes.Count > 0 ||
                employesAjoutes.Count > 0 ||
                projetsAjoutes.Count > 0 ||
                rolesAjoutes.Count > 0 ||
                employesProjetsAjoutes.Count > 0 ||

                // Vérifie les modifications.
                departementsModifies.Count > 0 ||
                employesModifies.Count > 0 ||
                projetsModifies.Count > 0 ||
                rolesModifies.Count > 0 ||
                employesProjetsModifies.Count > 0 ||

                // Vérifie les suppressions.
                departementsSupprimes.Count > 0 ||
                employesSupprimes.Count > 0 ||
                projetsSupprimes.Count > 0 ||
                rolesSupprimes.Count > 0 ||
                employesProjetsSupprimes.Count > 0;
        }

        // VÉRIFICATION AVANT LA NAVIGATION
        private bool VerifierModificationsEnAttente()
        {
            // Vérifie si des opérations sont en attente.
            if (OperationsEnAttente())
            {
                MessageBox.Show(
                    "Des opérations sont en attente.\n" +
                    "Veuillez les enregistrer avant de changer d'affichage.",
                    "Opérations en attente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                // Interdit le changement d'affichage.
                return false;
            }

            // Autorise le changement d'affichage.
            return true;
        }
        // VÉRIFICATION AVANT LA FERMETURE
        private void Form1_FormClosing( object? sender, FormClosingEventArgs e)
        {
            // Empêche la fermeture pendant une opération.
            if (chargementEnCours)
            {
                e.Cancel = true;
                return;
            }

            // Vérifie les opérations en attente.
            if (OperationsEnAttente())
            {
                DialogResult resultat = MessageBox.Show(
                    "Des opérations ne sont pas enregistrées.\n" +
                    "Voulez-vous vraiment quitter sans enregistrer ?",
                    "Confirmation de fermeture",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                // Annule la fermeture si l'utilisateur refuse.
                if (resultat != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }
        // BOUTON ENREGISTREMENT 
        private async void btnEnregistrer_Click(object sender, EventArgs e)
        {

            // Empêche plusieurs opérations simultanées.
            if (chargementEnCours)
                return;

            // Vérifie si aucune opération n'est en attente.
            if (!OperationsEnAttente())
            {
                MessageBox.Show(
                    "Aucune opération à enregistrer.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // Demande une confirmation avant l'enregistrement.
            DialogResult resultat = MessageBox.Show(
                "Voulez-vous enregistrer les modifications ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2
            );

            // Annule l'opération si l'utilisateur répond Non.
            if (resultat != DialogResult.Yes)
                return;

            try
            {
                // Indique qu'un enregistrement est en cours.
                chargementEnCours = true;
                pnlMenu.Enabled = false;
                prgChargement.Visible = true;
                lblChargement.Text = "Enregistrement...";

                // Prépare les options de connexion.
                var options =
                    new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                // Ouvre le contexte de la base de données.
                using (var db = new ApplicationDbContext(options))
                {
                    // ENREGISTREMENT DES DÉPARTEMENTS

                    // ==========================================
                    // VALIDATION DES RÔLES
                    // ==========================================

                    // Parcourt tous les rôles en attente.
                    foreach (var role in rolesAjoutes)
                    {
                        // Vérifie si le rôle existe déjà dans PostgreSQL.
                        bool existe = await db.Roles.AnyAsync(
                            r => r.NomRole.ToLower() == role.NomRole.ToLower()
                        );

                        // Interrompt l'enregistrement en cas de doublon.
                        if (existe)
                        {
                            throw new InvalidOperationException(
                                "Ce rôle existe déjà : " + role.NomRole
                            );
                        }
                    }


                    // Vérifie les associations avant leur enregistrement.
                    foreach (var association in employesProjetsAjoutes)
                    {
                        // Vérifie si l'association existe déjà.
                        bool existe = await db.EmployesProjets.AnyAsync(ep =>
                            ep.IdEmploye == association.IdEmploye &&
                            ep.IdProjet == association.IdProjet);

                        if (existe)
                        {
                            throw new InvalidOperationException(
                                "Cette association existe déjà."
                            );
                        }

                        // Vérifie si l'employé existe.
                        bool employeExiste = await db.Employes.AnyAsync(e =>
                            e.IdEmploye == association.IdEmploye);

                        if (!employeExiste)
                        {
                            throw new InvalidOperationException(
                                "L'employé sélectionné n'existe plus."
                            );
                        }

                        // Vérifie si le projet existe.
                        bool projetExiste = await db.Projets.AnyAsync(p =>
                            p.IdProjet == association.IdProjet);

                        if (!projetExiste)
                        {
                            throw new InvalidOperationException(
                                "Le projet sélectionné n'existe plus."
                            );
                        }

                        // Vérifie si le rôle existe.
                        bool roleExiste = await db.Roles.AnyAsync(r =>
                            r.IdRole == association.IdRole);

                        if (!roleExiste)
                        {
                            throw new InvalidOperationException(
                                "Le rôle sélectionné n'existe plus."
                            );
                        }
                    }
                    // Prépare les nouveaux départements.
                    var nouveauxDepartements = departementsAjoutes
                        .Select(d => new Departement
                        {
                            NomDepartement = d.NomDepartement
                        })
                        .ToList();

                    // Ajoute les nouveaux départements.
                    db.Departements.AddRange(nouveauxDepartements);


                    // ENREGISTREMENT DES EMPLOYÉS

                    var nouveauxEmployes = employesAjoutes
                        .Select(e => new Employe
                        {
                            Prenom = e.Prenom,
                            Nom = e.Nom,
                            DateEmbauche = e.DateEmbauche,
                            DateFinEmploi = e.DateFinEmploi,
                            IdDepartement = e.IdDepartement,
                            Salaire = e.Salaire
                        })
                        .ToList();

                    // Prépare l'insertion des employés.
                    db.Employes.AddRange(nouveauxEmployes);


                    // Prépare les nouveaux projets à enregistrer.
                    var nouveauxProjets = projetsAjoutes.Select(p => new Projet
                    {
                        NomProjet = p.NomProjet,
                        DateDebut = p.DateDebut,
                        DateFin = p.DateFin
                    }).ToList();

                    // Ajoute les projets au contexte Entity Framework.
                    db.Projets.AddRange(nouveauxProjets);

                    // ==========================================
                    // ENREGISTREMENT DES RÔLES
                    // ==========================================

                    // Prépare les nouveaux rôles sans modifier les clés primaires.
                    var nouveauxRoles = rolesAjoutes
                        .Select(r => new Role
                        {
                            NomRole = r.NomRole
                        })
                        .ToList();

                    // Ajoute les rôles au contexte Entity Framework.
                    db.Roles.AddRange(nouveauxRoles);

                    // Prépare les nouvelles associations.
                    var nouvellesAssociations = employesProjetsAjoutes
                        .Select(ep => new EmployeProjet
                        {
                            IdEmploye = ep.IdEmploye,
                            IdProjet = ep.IdProjet,
                            IdRole = ep.IdRole
                        })
                        .ToList();

                    // Ajoute les associations au contexte Entity Framework.
                    db.EmployesProjets.AddRange(nouvellesAssociations);
                    // Parcourt les départements modifiés.
                    foreach (var departementModifie in departementsModifies)
                    {
                        // Recherche le département dans la base de données.
                        var departement = await db.Departements.FindAsync(
                            departementModifie.IdDepartement);

                        // Vérifie si le département existe toujours.
                        if (departement == null)
                        {
                            throw new InvalidOperationException(
                                "Le département sélectionné n'existe plus.");
                        }

                        // Vérifie si le nouveau nom est déjà utilisé.
                        bool existe = await db.Departements.AnyAsync(d =>
                            d.IdDepartement != departementModifie.IdDepartement &&
                            d.NomDepartement.ToLower() ==
                            departementModifie.NomDepartement.ToLower());

                        if (existe)
                        {
                            throw new InvalidOperationException(
                                "Ce nom de département existe déjà.");
                        }

                        // Vérifie les conflits avec les ajouts en attente.
                        if (departementsAjoutes.Any(d =>
                            d.NomDepartement.Equals(
                                departementModifie.NomDepartement,
                                StringComparison.OrdinalIgnoreCase)))
                        {
                            throw new InvalidOperationException(
                                "Ce nom est déjà utilisé dans un ajout en attente.");
                        }

                        // Modifie uniquement le nom du département.
                        departement.NomDepartement =
                            departementModifie.NomDepartement;
                    }

                    // ==========================================
                    // ENREGISTREMENT DES EMPLOYÉS MODIFIÉS
                    // ==========================================

                    // Parcourt les employés modifiés.
                    foreach (var employeModifie in employesModifies)
                    {
                        // Recherche l'employé dans PostgreSQL.
                        var employe = await db.Employes.FindAsync(
                            employeModifie.IdEmploye);

                        // Vérifie si l'employé existe toujours.
                        if (employe == null)
                        {
                            throw new InvalidOperationException(
                                "L'employé sélectionné n'existe plus.");
                        }

                        // Vérifie si un autre employé possède le même nom.
                        bool existe = await db.Employes.AnyAsync(e =>
                            e.IdEmploye != employeModifie.IdEmploye &&
                            e.Prenom.ToLower() == employeModifie.Prenom.ToLower() &&
                            e.Nom.ToLower() == employeModifie.Nom.ToLower());

                        if (existe)
                        {
                            throw new InvalidOperationException(
                                "Cet employé existe déjà.");
                        }

                        // Vérifie les conflits avec les ajouts en attente.
                        if (employesAjoutes.Any(e =>
                            e.Prenom.Equals(employeModifie.Prenom,
                                StringComparison.OrdinalIgnoreCase) &&
                            e.Nom.Equals(employeModifie.Nom,
                                StringComparison.OrdinalIgnoreCase)))
                        {
                            throw new InvalidOperationException(
                                "Cet employé est déjà présent dans les ajouts en attente.");
                        }

                        // Vérifie la cohérence des dates.
                        if (employeModifie.DateFinEmploi.HasValue &&
                            employeModifie.DateFinEmploi.Value <
                            employeModifie.DateEmbauche)
                        {
                            throw new InvalidOperationException(
                                "La date de fin d'emploi est invalide.");
                        }

                        // Vérifie l'existence du département.
                        if (employeModifie.IdDepartement.HasValue)
                        {
                            bool departementExiste =
                                await db.Departements.AnyAsync(d =>
                                    d.IdDepartement == employeModifie.IdDepartement);

                            if (!departementExiste)
                            {
                                throw new InvalidOperationException(
                                    "Le département sélectionné n'existe plus.");
                            }
                        }

                        // Vérifie la validité du salaire.
                        if (employeModifie.Salaire.HasValue &&
                            employeModifie.Salaire.Value < 0)
                        {
                            throw new InvalidOperationException(
                                "Le salaire ne peut pas être négatif.");
                        }

                        // Actualise les informations sans modifier la clé primaire.
                        employe.Prenom = employeModifie.Prenom;
                        employe.Nom = employeModifie.Nom;
                        employe.DateEmbauche = employeModifie.DateEmbauche;
                        employe.DateFinEmploi = employeModifie.DateFinEmploi;
                        employe.IdDepartement = employeModifie.IdDepartement;
                        employe.Salaire = employeModifie.Salaire;
                    }
                    // ==========================================
                    // ENREGISTREMENT DES PROJETS MODIFIÉS
                    // ==========================================

                    // Parcourt les projets modifiés.
                    foreach (var projetModifie in projetsModifies)
                    {
                        // Recherche le projet dans PostgreSQL.
                        var projet = await db.Projets.FindAsync(
                            projetModifie.IdProjet);

                        // Vérifie si le projet existe toujours.
                        if (projet == null)
                        {
                            throw new InvalidOperationException(
                                "Le projet sélectionné n'existe plus.");
                        }

                        // Vérifie si le nom est déjà utilisé.
                        bool existe = await db.Projets.AnyAsync(p =>
                            p.IdProjet != projetModifie.IdProjet &&
                            p.NomProjet.ToLower() ==
                            projetModifie.NomProjet.ToLower());

                        if (existe)
                        {
                            throw new InvalidOperationException(
                                "Ce nom de projet existe déjà.");
                        }

                        // Vérifie les conflits avec les ajouts en attente.
                        if (projetsAjoutes.Any(p =>
                            p.NomProjet.Equals(projetModifie.NomProjet,
                                StringComparison.OrdinalIgnoreCase)))
                        {
                            throw new InvalidOperationException(
                                "Ce projet est déjà présent dans les ajouts en attente.");
                        }

                        // Vérifie la cohérence des dates.
                        if (projetModifie.DateFin.HasValue &&
                            projetModifie.DateFin.Value < projetModifie.DateDebut)
                        {
                            throw new InvalidOperationException(
                                "La date de fin du projet est invalide.");
                        }

                        // Actualise les informations sans modifier la clé primaire.
                        projet.NomProjet = projetModifie.NomProjet;
                        projet.DateDebut = projetModifie.DateDebut;
                        projet.DateFin = projetModifie.DateFin;
                    }
                    // ==========================================
                    // ENREGISTREMENT DES RÔLES MODIFIÉS
                    // ==========================================

                    // Parcourt les rôles modifiés.
                    foreach (var roleModifie in rolesModifies)
                    {
                        // Recherche le rôle dans PostgreSQL.
                        var role = await db.Roles.FindAsync(
                            roleModifie.IdRole);

                        // Vérifie si le rôle existe toujours.
                        if (role == null)
                        {
                            throw new InvalidOperationException(
                                "Le rôle sélectionné n'existe plus.");
                        }

                        // Vérifie si le nom est déjà utilisé.
                        bool existe = await db.Roles.AnyAsync(r =>
                            r.IdRole != roleModifie.IdRole &&
                            r.NomRole.ToLower() ==
                            roleModifie.NomRole.ToLower());

                        if (existe)
                        {
                            throw new InvalidOperationException(
                                "Ce nom de rôle existe déjà.");
                        }

                        // Vérifie les conflits avec les ajouts en attente.
                        if (rolesAjoutes.Any(r =>
                            r.NomRole.Equals(roleModifie.NomRole,
                                StringComparison.OrdinalIgnoreCase)))
                        {
                            throw new InvalidOperationException(
                                "Ce rôle est déjà présent dans les ajouts en attente.");
                        }

                        // Actualise uniquement le nom du rôle.
                        role.NomRole = roleModifie.NomRole;
                    }
                    // ==========================================
                    // ENREGISTREMENT DES ASSOCIATIONS MODIFIÉES
                    // ==========================================

                    // Parcourt les associations modifiées.
                    foreach (var associationModifiee in employesProjetsModifies)
                    {
                        // Recherche l'association avec sa clé primaire composée.
                        var association = await db.EmployesProjets.FindAsync(
                            associationModifiee.IdEmploye,
                            associationModifiee.IdProjet);

                        // Vérifie si l'association existe toujours.
                        if (association == null)
                        {
                            throw new InvalidOperationException(
                                "L'association sélectionnée n'existe plus.");
                        }

                        // Vérifie si le nouveau rôle existe.
                        bool roleExiste = await db.Roles.AnyAsync(r =>
                            r.IdRole == associationModifiee.IdRole);

                        if (!roleExiste)
                        {
                            throw new InvalidOperationException(
                                "Le rôle sélectionné n'existe plus.");
                        }

                        // Actualise uniquement le rôle de l'association.
                        association.IdRole = associationModifiee.IdRole;
                    }
                    // ==========================================
                    // SUPPRESSION DES ASSOCIATIONS
                    // ==========================================

                    // Parcourt les associations à supprimer.
                    foreach (var associationSupprimee in employesProjetsSupprimes)
                    {
                        // Recherche l'association avec sa clé primaire composée.
                        var association = await db.EmployesProjets.FindAsync(
                            associationSupprimee.IdEmploye,
                            associationSupprimee.IdProjet);

                        // Vérifie si l'association existe toujours.
                        if (association == null)
                        {
                            throw new InvalidOperationException(
                                "L'association à supprimer n'existe plus.");
                        }

                        // Prépare la suppression.
                        db.EmployesProjets.Remove(association);
                    }
                    // ==========================================
                    // SUPPRESSION DES EMPLOYÉS
                    // ==========================================

                    // Parcourt les employés à supprimer.
                    foreach (var employeSupprime in employesSupprimes)
                    {
                        // Recherche l'employé dans PostgreSQL.
                        var employe = await db.Employes.FindAsync(
                            employeSupprime.IdEmploye);

                        // Vérifie si l'employé existe toujours.
                        if (employe == null)
                        {
                            throw new InvalidOperationException(
                                "L'employé à supprimer n'existe plus.");
                        }

                        // Vérifie les dépendances dans PostgreSQL.
                        bool utilise = await db.EmployesProjets.AnyAsync(ep =>
                            ep.IdEmploye == employeSupprime.IdEmploye);

                        // Vérifie également les associations en attente.
                        if (utilise || employesProjetsAjoutes.Any(ep =>
                            ep.IdEmploye == employeSupprime.IdEmploye))
                        {
                            throw new InvalidOperationException(
                                "Impossible de supprimer cet employé : " +
                                "il participe à un projet.");
                        }

                        // Prépare la suppression.
                        db.Employes.Remove(employe);
                    }
                    // ==========================================
                    // SUPPRESSION DES PROJETS
                    // ==========================================

                    // Parcourt les projets à supprimer.
                    foreach (var projetSupprime in projetsSupprimes)
                    {
                        // Recherche le projet dans PostgreSQL.
                        var projet = await db.Projets.FindAsync(
                            projetSupprime.IdProjet);

                        // Vérifie si le projet existe toujours.
                        if (projet == null)
                        {
                            throw new InvalidOperationException(
                                "Le projet à supprimer n'existe plus.");
                        }

                        // Vérifie les dépendances dans PostgreSQL.
                        bool utilise = await db.EmployesProjets.AnyAsync(ep =>
                            ep.IdProjet == projetSupprime.IdProjet);

                        // Vérifie également les associations en attente.
                        if (utilise || employesProjetsAjoutes.Any(ep =>
                            ep.IdProjet == projetSupprime.IdProjet))
                        {
                            throw new InvalidOperationException(
                                "Impossible de supprimer ce projet : " +
                                "des employés y sont associés.");
                        }

                        // Prépare la suppression.
                        db.Projets.Remove(projet);
                    }
                    // ==========================================
                    // SUPPRESSION DES RÔLES
                    // ==========================================

                    // Parcourt les rôles à supprimer.
                    foreach (var roleSupprime in rolesSupprimes)
                    {
                        // Recherche le rôle dans PostgreSQL.
                        var role = await db.Roles.FindAsync(
                            roleSupprime.IdRole);

                        // Vérifie si le rôle existe toujours.
                        if (role == null)
                        {
                            throw new InvalidOperationException(
                                "Le rôle à supprimer n'existe plus.");
                        }

                        // Vérifie les dépendances dans PostgreSQL.
                        bool utilise = await db.EmployesProjets.AnyAsync(ep =>
                            ep.IdRole == roleSupprime.IdRole);

                        // Vérifie les ajouts et modifications en attente.
                        if (utilise ||
                            employesProjetsAjoutes.Any(ep =>
                                ep.IdRole == roleSupprime.IdRole) ||
                            employesProjetsModifies.Any(ep =>
                                ep.IdRole == roleSupprime.IdRole))
                        {
                            throw new InvalidOperationException(
                                "Impossible de supprimer ce rôle : " +
                                "il est utilisé dans une association.");
                        }

                        // Prépare la suppression.
                        db.Roles.Remove(role);
                    }
                    // ==========================================
                    // SUPPRESSION DES DÉPARTEMENTS
                    // ==========================================

                    // Parcourt les départements à supprimer.
                    foreach (var departementSupprime in departementsSupprimes)
                    {
                        // Recherche le département dans PostgreSQL.
                        var departement = await db.Departements.FindAsync(
                            departementSupprime.IdDepartement);

                        // Vérifie si le département existe toujours.
                        if (departement == null)
                        {
                            throw new InvalidOperationException(
                                "Le département à supprimer n'existe plus.");
                        }

                        // Vérifie les dépendances dans PostgreSQL.
                        bool utilise = await db.Employes.AnyAsync(e =>
                            e.IdDepartement == departementSupprime.IdDepartement);

                        // Vérifie les ajouts et modifications en attente.
                        if (utilise ||
                            employesAjoutes.Any(e =>
                                e.IdDepartement == departementSupprime.IdDepartement) ||
                            employesModifies.Any(e =>
                                e.IdDepartement == departementSupprime.IdDepartement))
                        {
                            throw new InvalidOperationException(
                                "Impossible de supprimer ce département : " +
                                "des employés y sont associés.");
                        }

                        // Prépare la suppression.
                        db.Departements.Remove(departement);
                    }

                    // ENREGISTREMENT DANS POSTGRESQL

                    await db.SaveChangesAsync();
                }

                // ==========================================
                // NETTOYAGE DES LISTES TEMPORAIRES
                // ==========================================

                // Vide les listes des ajouts.
                departementsAjoutes.Clear();
                employesAjoutes.Clear();
                projetsAjoutes.Clear();
                rolesAjoutes.Clear();
                employesProjetsAjoutes.Clear();

                // Vide les listes des modifications.
                departementsModifies.Clear();
                employesModifies.Clear();
                projetsModifies.Clear();
                rolesModifies.Clear();
                employesProjetsModifies.Clear();

                // Vide les listes des suppressions.
                departementsSupprimes.Clear();
                employesSupprimes.Clear();
                projetsSupprimes.Clear();
                rolesSupprimes.Clear();
                employesProjetsSupprimes.Clear();

                // Informe l'utilisateur.
                lblChargement.Text = "Enregistrement réussi";

                MessageBox.Show(
                    "Les modifications ont été enregistrées.",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                // Affiche l'erreur sans supprimer les ajouts en attente.
                lblChargement.Text = "Erreur d'enregistrement";

                MessageBox.Show(
                    ex.GetBaseException().Message,
                    "Erreur d'enregistrement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }
            finally
            {
                // Rétablit le fonctionnement normal de l'interface.
                chargementEnCours = false;
                pnlMenu.Enabled = true;
                prgChargement.Visible = false;
            }

            // Recharge les données depuis PostgreSQL.
            if (rechargerDonnees != null)
            {
                await rechargerDonnees();
            }

            // Masque la propriété de navigation des employés.
            if (tableActuelle == "employes" &&
                dgvDonnees.Columns.Contains("Departement"))
            {
                dgvDonnees.Columns["Departement"].Visible = false;
            }
        }

        // VÉRIFICATION DES DÉPENDANCES DU DÉPARTEMENT
        private async Task<bool> DepartementUtiliseAsync(int idDepartement)
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            using (var db = new ApplicationDbContext(options))
            {
                // Vérifie si le département possède des employés.
                return await db.Employes.AnyAsync(e =>
                    e.IdDepartement == idDepartement);
            }
        }
       
        // VÉRIFICATION DES DÉPENDANCES DE L'EMPLOYÉ
        private async Task<bool> EmployeUtiliseAsync(int idEmploye)
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            using (var db = new ApplicationDbContext(options))
            {
                // Vérifie si l'employé participe à un projet.
                return await db.EmployesProjets.AnyAsync(ep =>
                    ep.IdEmploye == idEmploye);
            }
        }

        // VÉRIFICATION DES DÉPENDANCES DU PROJET
        private async Task<bool> ProjetUtiliseAsync(int idProjet)
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            using (var db = new ApplicationDbContext(options))
            {
                // Vérifie si des employés participent au projet.
                return await db.EmployesProjets.AnyAsync(ep =>
                    ep.IdProjet == idProjet);
            }
        }

        // VÉRIFICATION DES DÉPENDANCES DU RÔLE
        private async Task<bool> RoleUtiliseAsync(int idRole)
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            using (var db = new ApplicationDbContext(options))
            {
                // Vérifie si le rôle est utilisé dans une association.
                return await db.EmployesProjets.AnyAsync(ep =>
                    ep.IdRole == idRole);
            }
        }

        // VALIDATION AVANT ENREGISTREMENT
        private void VerifierDonneesEnAttente()
        {
            // Vérifie les départements.
            foreach (var departement in
                departementsAjoutes.Concat(departementsModifies))
            {
                ValidationDonnees.VerifierTexte(
                    departement.NomDepartement,
                    "Le nom du département");
            }

            // Vérifie les employés.
            foreach (var employe in
                employesAjoutes.Concat(employesModifies))
            {
                ValidationDonnees.VerifierTexte(
                    employe.Prenom, "Le prénom");

                ValidationDonnees.VerifierTexte(
                    employe.Nom, "Le nom");

                ValidationDonnees.VerifierDates(
                    employe.DateEmbauche,
                    employe.DateFinEmploi);

                ValidationDonnees.VerifierSalaire(
                    employe.Salaire);

                if (employe.IdDepartement.HasValue)
                {
                    ValidationDonnees.VerifierIdentifiant(
                        employe.IdDepartement.Value,
                        "Le département");
                }
            }

            // Vérifie les projets.
            foreach (var projet in
                projetsAjoutes.Concat(projetsModifies))
            {
                ValidationDonnees.VerifierTexte(
                    projet.NomProjet,
                    "Le nom du projet");

                ValidationDonnees.VerifierDates(
                    projet.DateDebut,
                    projet.DateFin);
            }

            // Vérifie les rôles.
            foreach (var role in
                rolesAjoutes.Concat(rolesModifies))
            {
                ValidationDonnees.VerifierTexte(
                    role.NomRole, "Le nom du rôle");
            }

            // Vérifie les associations.
            foreach (var association in
                employesProjetsAjoutes.Concat(employesProjetsModifies))
            {
                ValidationDonnees.VerifierIdentifiant(
                    association.IdEmploye, "L'employé");

                ValidationDonnees.VerifierIdentifiant(
                    association.IdProjet, "Le projet");

                ValidationDonnees.VerifierIdentifiant(
                    association.IdRole, "Le rôle");
            }
        }
        //BOUTON MODIFIER
        private async void btnModifier_Click(object sender, EventArgs e)
        {
            // Empêche plusieurs opérations simultanées.
            if (chargementEnCours)
                return;

            try
            {
                // Active l'indicateur de chargement.
                chargementEnCours = true;
                pnlMenu.Enabled = false;
                prgChargement.Visible = true;

                // ==========================================
                // MODIFICATION D'UN DÉPARTEMENT
                // ==========================================

                if (tableActuelle == "departements")
                {
                    // Récupère le département sélectionné.
                    if (dgvDonnees.CurrentRow?.DataBoundItem
                        is not Departement departement)
                    {
                        MessageBox.Show("Veuillez sélectionner un département.");
                        return;
                    }

                    // Vérifie que le département est déjà enregistré.
                    if (departement.IdDepartement == 0)
                    {
                        MessageBox.Show("Veuillez d'abord enregistrer ce département.");
                        return;
                    }

                    // Ouvre le formulaire de modification.
                    using (FormSaisie formulaire = new FormSaisie(departement))
                    {
                        if (formulaire.ShowDialog(this) != DialogResult.OK)
                            return;

                        // Récupère le nouveau nom.
                        string nouveauNom = formulaire.NomDepartement;

                        // Vérifie si le nom a changé.
                        if (departement.NomDepartement == nouveauNom)
                            return;

                        // Vérifie les doublons.
                        if (await DepartementModificationExisteAsync(
                            departement.IdDepartement, nouveauNom) ||

                            departementsAjoutes.Any(d =>
                                d.NomDepartement.Equals(nouveauNom,
                                    StringComparison.OrdinalIgnoreCase)) ||

                            departementsModifies.Any(d =>
                                d.IdDepartement != departement.IdDepartement &&
                                d.NomDepartement.Equals(nouveauNom,
                                    StringComparison.OrdinalIgnoreCase)))
                        {
                            MessageBox.Show("Ce nom de département existe déjà.");
                            return;
                        }

                        // Crée une copie du département modifié.
                        Departement departementModifie = new Departement
                        {
                            IdDepartement = departement.IdDepartement,
                            NomDepartement = nouveauNom
                        };

                        // Retire une éventuelle modification précédente.
                        departementsModifies.RemoveAll(d =>
                            d.IdDepartement == departement.IdDepartement);

                        // Ajoute la nouvelle modification.
                        departementsModifies.Add(departementModifie);

                        // Actualise les données affichées.
                        departement.NomDepartement = nouveauNom;
                    }
                }


                // ==========================================
                // MODIFICATION D'UN EMPLOYÉ
                // ==========================================

                else if (tableActuelle == "employes")
                {
                    // Récupère l'employé sélectionné.
                    if (dgvDonnees.CurrentRow?.DataBoundItem
                        is not Employe employe)
                    {
                        MessageBox.Show("Veuillez sélectionner un employé.");
                        return;
                    }

                    // Vérifie que l'employé est déjà enregistré.
                    if (employe.IdEmploye == 0)
                    {
                        MessageBox.Show("Veuillez d'abord enregistrer cet employé.");
                        return;
                    }

                    // Ouvre le formulaire de modification.
                    using (FormSaisie formulaire = new FormSaisie(employe))
                    {
                        if (formulaire.ShowDialog(this) != DialogResult.OK)
                            return;

                        // Récupère les nouvelles informations.
                        Employe employeModifie = formulaire.RecupererEmploye();

                        // Conserve la clé primaire.
                        employeModifie.IdEmploye = employe.IdEmploye;

                        // Vérifie si les informations ont changé.
                        if (employe.Prenom == employeModifie.Prenom &&
                            employe.Nom == employeModifie.Nom &&
                            employe.DateEmbauche == employeModifie.DateEmbauche &&
                            employe.DateFinEmploi == employeModifie.DateFinEmploi &&
                            employe.IdDepartement == employeModifie.IdDepartement &&
                            employe.Salaire == employeModifie.Salaire)
                        {
                            return;
                        }

                        // Vérifie les doublons.
                        if (await EmployeModificationExisteAsync(
                            employe.IdEmploye,
                            employeModifie.Prenom,
                            employeModifie.Nom) ||

                            employesAjoutes.Any(e =>
                                e.Prenom.Equals(employeModifie.Prenom,
                                    StringComparison.OrdinalIgnoreCase) &&
                                e.Nom.Equals(employeModifie.Nom,
                                    StringComparison.OrdinalIgnoreCase)) ||

                            employesModifies.Any(e =>
                                e.IdEmploye != employe.IdEmploye &&
                                e.Prenom.Equals(employeModifie.Prenom,
                                    StringComparison.OrdinalIgnoreCase) &&
                                e.Nom.Equals(employeModifie.Nom,
                                    StringComparison.OrdinalIgnoreCase)))
                        {
                            MessageBox.Show("Cet employé existe déjà.");
                            return;
                        }

                        // Retire une éventuelle modification précédente.
                        employesModifies.RemoveAll(e =>
                            e.IdEmploye == employe.IdEmploye);

                        // Ajoute l'employé à la liste des modifications.
                        employesModifies.Add(employeModifie);

                        // Actualise les informations dans le tableau.
                        employe.Prenom = employeModifie.Prenom;
                        employe.Nom = employeModifie.Nom;
                        employe.DateEmbauche = employeModifie.DateEmbauche;
                        employe.DateFinEmploi = employeModifie.DateFinEmploi;
                        employe.IdDepartement = employeModifie.IdDepartement;
                        employe.Salaire = employeModifie.Salaire;
                    }
                }


                // ==========================================
                // MODIFICATION D'UN PROJET
                // ==========================================

                else if (tableActuelle == "projets")
                {
                    // Récupère le projet sélectionné.
                    if (dgvDonnees.CurrentRow?.DataBoundItem
                        is not Projet projet)
                    {
                        MessageBox.Show("Veuillez sélectionner un projet.");
                        return;
                    }

                    // Vérifie que le projet est déjà enregistré.
                    if (projet.IdProjet == 0)
                    {
                        MessageBox.Show("Veuillez d'abord enregistrer ce projet.");
                        return;
                    }

                    // Ouvre le formulaire de modification.
                    using (FormSaisie formulaire = new FormSaisie(projet))
                    {
                        if (formulaire.ShowDialog(this) != DialogResult.OK)
                            return;

                        // Récupère les nouvelles informations.
                        Projet projetModifie = formulaire.RecupererProjet();

                        // Conserve la clé primaire.
                        projetModifie.IdProjet = projet.IdProjet;

                        // Vérifie si les informations ont changé.
                        if (projet.NomProjet == projetModifie.NomProjet &&
                            projet.DateDebut == projetModifie.DateDebut &&
                            projet.DateFin == projetModifie.DateFin)
                        {
                            return;
                        }

                        // Vérifie les doublons.
                        if (await ProjetModificationExisteAsync(
                            projet.IdProjet, projetModifie.NomProjet) ||

                            projetsAjoutes.Any(p =>
                                p.NomProjet.Equals(projetModifie.NomProjet,
                                    StringComparison.OrdinalIgnoreCase)) ||

                            projetsModifies.Any(p =>
                                p.IdProjet != projet.IdProjet &&
                                p.NomProjet.Equals(projetModifie.NomProjet,
                                    StringComparison.OrdinalIgnoreCase)))
                        {
                            MessageBox.Show("Ce projet existe déjà.");
                            return;
                        }

                        // Retire une éventuelle modification précédente.
                        projetsModifies.RemoveAll(p =>
                            p.IdProjet == projet.IdProjet);

                        // Ajoute le projet à la liste des modifications.
                        projetsModifies.Add(projetModifie);

                        // Actualise les informations dans le tableau.
                        projet.NomProjet = projetModifie.NomProjet;
                        projet.DateDebut = projetModifie.DateDebut;
                        projet.DateFin = projetModifie.DateFin;
                    }
                }


                // ==========================================
                // MODIFICATION D'UN RÔLE
                // ==========================================

                else if (tableActuelle == "roles")
                {
                    // Récupère le rôle sélectionné.
                    if (dgvDonnees.CurrentRow?.DataBoundItem
                        is not Role role)
                    {
                        MessageBox.Show("Veuillez sélectionner un rôle.");
                        return;
                    }

                    // Vérifie que le rôle est déjà enregistré.
                    if (role.IdRole == 0)
                    {
                        MessageBox.Show("Veuillez d'abord enregistrer ce rôle.");
                        return;
                    }

                    // Ouvre le formulaire de modification.
                    using (FormSaisie formulaire = new FormSaisie(role))
                    {
                        if (formulaire.ShowDialog(this) != DialogResult.OK)
                            return;

                        // Récupère les nouvelles informations.
                        Role roleModifie = formulaire.RecupererRole();

                        // Conserve la clé primaire.
                        roleModifie.IdRole = role.IdRole;

                        // Vérifie si le nom a changé.
                        if (role.NomRole == roleModifie.NomRole)
                            return;

                        // Vérifie les doublons.
                        if (await RoleModificationExisteAsync(
                            role.IdRole, roleModifie.NomRole) ||

                            rolesAjoutes.Any(r =>
                                r.NomRole.Equals(roleModifie.NomRole,
                                    StringComparison.OrdinalIgnoreCase)) ||

                            rolesModifies.Any(r =>
                                r.IdRole != role.IdRole &&
                                r.NomRole.Equals(roleModifie.NomRole,
                                    StringComparison.OrdinalIgnoreCase)))
                        {
                            MessageBox.Show("Ce rôle existe déjà.");
                            return;
                        }

                        // Retire une éventuelle modification précédente.
                        rolesModifies.RemoveAll(r =>
                            r.IdRole == role.IdRole);

                        // Ajoute le rôle à la liste des modifications.
                        rolesModifies.Add(roleModifie);

                        // Actualise les informations dans le tableau.
                        role.NomRole = roleModifie.NomRole;
                    }
                }


                // ==========================================
                // MODIFICATION D'UNE ASSOCIATION
                // ==========================================

                else if (tableActuelle == "employes_projets")
                {
                    // Récupère l'association sélectionnée.
                    if (dgvDonnees.CurrentRow?.DataBoundItem
                        is not EmployeProjet association)
                    {
                        MessageBox.Show("Veuillez sélectionner une association.");
                        return;
                    }

                    // Vérifie que l'association est déjà enregistrée.
                    if (employesProjetsAjoutes.Any(ep =>
                        ep.IdEmploye == association.IdEmploye &&
                        ep.IdProjet == association.IdProjet))
                    {
                        MessageBox.Show("Veuillez d'abord enregistrer cette association.");
                        return;
                    }

                    // Ouvre le formulaire de modification.
                    using (FormSaisie formulaire = new FormSaisie(association))
                    {
                        if (formulaire.ShowDialog(this) != DialogResult.OK)
                            return;

                        // Récupère les nouvelles informations.
                        EmployeProjet associationModifiee =
                            formulaire.RecupererEmployeProjet();

                        // Conserve les deux parties de la clé primaire.
                        associationModifiee.IdEmploye = association.IdEmploye;
                        associationModifiee.IdProjet = association.IdProjet;

                        // Vérifie si le rôle a changé.
                        if (association.IdRole == associationModifiee.IdRole)
                            return;

                        // Vérifie que le nouveau rôle existe toujours.
                        var options =
                            new DbContextOptionsBuilder<ApplicationDbContext>()
                            .Options;

                        using (var db = new ApplicationDbContext(options))
                        {
                            if (!await db.Roles.AnyAsync(r =>
                                r.IdRole == associationModifiee.IdRole))
                            {
                                MessageBox.Show("Le rôle sélectionné n'existe plus.");
                                return;
                            }
                        }

                        // Retire une éventuelle modification précédente.
                        employesProjetsModifies.RemoveAll(ep =>
                            ep.IdEmploye == association.IdEmploye &&
                            ep.IdProjet == association.IdProjet);

                        // Ajoute l'association à la liste des modifications.
                        employesProjetsModifies.Add(associationModifiee);

                        // Actualise uniquement le rôle.
                        association.IdRole = associationModifiee.IdRole;
                    }
                }

                else
                {
                    // Empêche la modification des relations.
                    MessageBox.Show("Veuillez sélectionner une table modifiable.");
                    return;
                }



                // ==========================================
                // ACTUALISATION DE L'AFFICHAGE
                // ==========================================

                // Actualise le tableau.
                dgvDonnees.Refresh();

                // Informe l'utilisateur.
                MessageBox.Show(
                    "Enregistrement modifié temporairement.",
                    "Modification réussie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Affiche les erreurs rencontrées.
                MessageBox.Show(
                    ex.Message,
                    "Erreur de modification",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Rétablit le fonctionnement normal de l'interface.
                chargementEnCours = false;
                pnlMenu.Enabled = true;
                prgChargement.Visible = false;

                // Calcule le nombre total de modifications.
                int totalModifications =
                    departementsModifies.Count +
                    employesModifies.Count +
                    projetsModifies.Count +
                    rolesModifies.Count +
                    employesProjetsModifies.Count;

                // Affiche le nombre de modifications en attente.
                lblChargement.Text =
                    "Modifications en attente : " + totalModifications;
            }
        }

        // RETIRER UN ENREGISTREMENT DE L'AFFICHAGE
        private void RetirerEnregistrementAffichage<T>(T enregistrement)
        {
            // Récupère la liste actuellement affichée.
            if (dgvDonnees.DataSource is List<T> donnees)
            {
                // Mémorise la position sélectionnée.
                int position = dgvDonnees.CurrentRow?.Index ?? 0;

                // Retire l'enregistrement de la liste.
                donnees.Remove(enregistrement);

                // Actualise la source de données.
                dgvDonnees.DataSource = null;
                dgvDonnees.DataSource = donnees;

                // Masque la propriété de navigation des employés.
                if (dgvDonnees.Columns.Contains("Departement"))
                {
                    dgvDonnees.Columns["Departement"].Visible = false;
                }

                // Masque les propriétés de navigation des associations.
                if (tableActuelle == "employes_projets")
                {
                    if (dgvDonnees.Columns.Contains("Employe"))
                        dgvDonnees.Columns["Employe"].Visible = false;

                    if (dgvDonnees.Columns.Contains("Projet"))
                        dgvDonnees.Columns["Projet"].Visible = false;

                    if (dgvDonnees.Columns.Contains("Role"))
                        dgvDonnees.Columns["Role"].Visible = false;
                }

                // Sélectionne un autre enregistrement.
                if (donnees.Count > 0)
                {
                    SelectionnerEnregistrement(
                        Math.Min(position, donnees.Count - 1));
                }
            }
        }
        // BOUTON SUPPRIMER
        private async void btnSupprimer_Click(object sender, EventArgs e)
        {
            // Empêche plusieurs opérations simultanées.
            if (chargementEnCours)
                return;

            // Vérifie si un enregistrement est sélectionné.
            if (dgvDonnees.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un enregistrement.");
                return;
            }

            // Récupère l'enregistrement sélectionné.
            object? selection = dgvDonnees.CurrentRow.DataBoundItem;

            try
            {
                // Active l'indicateur de chargement.
                chargementEnCours = true;
                pnlMenu.Enabled = false;
                prgChargement.Visible = true;

                // Vérifie les données avant la confirmation.
                try
                {
                    VerifierDonneesEnAttente();
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Erreur de validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Demande une confirmation.
                DialogResult resultat = MessageBox.Show(
                    "Voulez-vous supprimer cet enregistrement ?",
                    "Confirmation de suppression",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (resultat != DialogResult.Yes)
                    return;


                // ==========================================
                // SUPPRESSION D'UN DÉPARTEMENT
                // ==========================================

                if (tableActuelle == "departements" &&
                    selection is Departement departement)
                {
                    // Annule un ajout non enregistré.
                    if (!departementsAjoutes.Remove(departement))
                    {
                        // Vérifie les dépendances.
                        if (await DepartementUtiliseAsync(
                            departement.IdDepartement) ||

                            employesAjoutes.Any(e =>
                                e.IdDepartement == departement.IdDepartement) ||

                            employesModifies.Any(e =>
                                e.IdDepartement == departement.IdDepartement))
                        {
                            MessageBox.Show(
                                "Ce département est utilisé par des employés.");
                            return;
                        }

                        // Annule les modifications précédentes.
                        departementsModifies.RemoveAll(d =>
                            d.IdDepartement == departement.IdDepartement);

                        // Ajoute le département aux suppressions.
                        departementsSupprimes.Add(departement);
                    }

                    // Actualise le tableau.
                    RetirerEnregistrementAffichage(departement);
                }


                // ==========================================
                // SUPPRESSION D'UN EMPLOYÉ
                // ==========================================

                else if (tableActuelle == "employes" &&
                         selection is Employe employe)
                {
                    // Annule un ajout non enregistré.
                    if (!employesAjoutes.Remove(employe))
                    {
                        // Vérifie les dépendances.
                        if (await EmployeUtiliseAsync(employe.IdEmploye) ||

                            employesProjetsAjoutes.Any(ep =>
                                ep.IdEmploye == employe.IdEmploye))
                        {
                            MessageBox.Show(
                                "Cet employé participe à un ou plusieurs projets.");
                            return;
                        }

                        // Annule les modifications précédentes.
                        employesModifies.RemoveAll(e =>
                            e.IdEmploye == employe.IdEmploye);

                        // Ajoute l'employé aux suppressions.
                        employesSupprimes.Add(employe);
                    }

                    // Actualise le tableau.
                    RetirerEnregistrementAffichage(employe);
                }


                // ==========================================
                // SUPPRESSION D'UN PROJET
                // ==========================================

                else if (tableActuelle == "projets" &&
                         selection is Projet projet)
                {
                    // Annule un ajout non enregistré.
                    if (!projetsAjoutes.Remove(projet))
                    {
                        // Vérifie les dépendances.
                        if (await ProjetUtiliseAsync(projet.IdProjet) ||

                            employesProjetsAjoutes.Any(ep =>
                                ep.IdProjet == projet.IdProjet))
                        {
                            MessageBox.Show(
                                "Des employés sont associés à ce projet.");
                            return;
                        }

                        // Annule les modifications précédentes.
                        projetsModifies.RemoveAll(p =>
                            p.IdProjet == projet.IdProjet);

                        // Ajoute le projet aux suppressions.
                        projetsSupprimes.Add(projet);
                    }

                    // Actualise le tableau.
                    RetirerEnregistrementAffichage(projet);
                }


                // ==========================================
                // SUPPRESSION D'UN RÔLE
                // ==========================================

                else if (tableActuelle == "roles" &&
                         selection is Role role)
                {
                    // Annule un ajout non enregistré.
                    if (!rolesAjoutes.Remove(role))
                    {
                        // Vérifie les dépendances.
                        if (await RoleUtiliseAsync(role.IdRole) ||

                            employesProjetsAjoutes.Any(ep =>
                                ep.IdRole == role.IdRole) ||

                            employesProjetsModifies.Any(ep =>
                                ep.IdRole == role.IdRole))
                        {
                            MessageBox.Show(
                                "Ce rôle est utilisé dans une association.");
                            return;
                        }

                        // Annule les modifications précédentes.
                        rolesModifies.RemoveAll(r =>
                            r.IdRole == role.IdRole);

                        // Ajoute le rôle aux suppressions.
                        rolesSupprimes.Add(role);
                    }

                    // Actualise le tableau.
                    RetirerEnregistrementAffichage(role);
                }


                // ==========================================
                // SUPPRESSION D'UNE ASSOCIATION
                // ==========================================

                else if (tableActuelle == "employes_projets" &&
                         selection is EmployeProjet association)
                {
                    // Annule un ajout non enregistré.
                    if (!employesProjetsAjoutes.Remove(association))
                    {
                        // Annule les modifications précédentes.
                        employesProjetsModifies.RemoveAll(ep =>
                            ep.IdEmploye == association.IdEmploye &&
                            ep.IdProjet == association.IdProjet);

                        // Ajoute l'association aux suppressions.
                        employesProjetsSupprimes.Add(association);
                    }

                    // Actualise le tableau.
                    RetirerEnregistrementAffichage(association);
                }

                else
                {
                    // Interdit la suppression depuis les relations.
                    MessageBox.Show(
                        "Veuillez sélectionner une table modifiable.");
                    return;
                }

                // Informe l'utilisateur.
                MessageBox.Show(
                    "Opération effectuée temporairement.",
                    "Suppression",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Affiche les erreurs rencontrées.
                MessageBox.Show(
                    ex.Message,
                    "Erreur de suppression",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Rétablit le fonctionnement de l'interface.
                chargementEnCours = false;
                pnlMenu.Enabled = true;
                prgChargement.Visible = false;

                // Calcule le nombre de suppressions en attente.
                int totalSuppressions =
                    departementsSupprimes.Count +
                    employesSupprimes.Count +
                    projetsSupprimes.Count +
                    rolesSupprimes.Count +
                    employesProjetsSupprimes.Count;

                // Actualise le message.
                lblChargement.Text =
                    "Suppressions en attente : " + totalSuppressions;
            }
        }
        // GESTION D'APPARENCE METTRE EN SUBRILLANCE LE BOUTON SELECTIONNE
        private void ColorerBouton(Button boutonActif)
        {
            foreach (Control controle in pnlMenu.Controls)
            {
                if (controle is Button bouton)
                {
                    bouton.BackColor = Color.LightGray;
                    bouton.ForeColor = Color.Black;
                }
            }

            boutonActif.BackColor = Color.RoyalBlue;
            boutonActif.ForeColor = Color.White;
        }
    }
}
