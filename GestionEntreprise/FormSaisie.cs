using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionEntreprise.Donnees;
using GestionEntreprise.Models;
using Microsoft.EntityFrameworkCore;


namespace GestionEntreprise
{
    public partial class FormSaisie : Form
    {
        // ==========================================
        // 1. VARIABLES
        // ==========================================

        // Mémorise le nom de la table sélectionnée.
        private string tableActuelle = "";

        // Champ permettant de saisir le nom du département.
        private TextBox txtNomDepartement = new TextBox();

        // CHAMPS DE SAISIE DES EMPLOYÉS

        // Permet de saisir le prénom de l'employé.
        private TextBox txtPrenom = new TextBox();

        // Permet de saisir le nom de l'employé.
        private TextBox txtNom = new TextBox();

        // Champ de l'identifiant de l'employé.
        private TextBox txtIdEmploye = new TextBox();

        // Champ de l'identifiant du projet.
        private TextBox txtIdProjet = new TextBox();

        // Champ de l'identifiant du rôle.
        private TextBox txtIdRole = new TextBox();

        // Permet de sélectionner la date d'embauche.
        private DateTimePicker dtpDateEmbauche = new DateTimePicker();

        // Permet de sélectionner la date de fin d'emploi.
        private DateTimePicker dtpDateFinEmploi = new DateTimePicker();

        // Permet de sélectionner un département.
        private ComboBox cbDepartement = new ComboBox();

        // Mémorise l'association en cours de modification.
        private EmployeProjet? associationActuelle = null;

        // Permet de saisir le salaire.
        private NumericUpDown nudSalaire = new NumericUpDown();

        // Indique si un salaire doit être renseigné.
        private CheckBox chkSalaire = new CheckBox();

        // Champ permettant d'afficher l'identifiant du département.
        private TextBox txtIdDepartement = new TextBox();

        // Mémorise le département actuel de l'employé.
        private int? idDepartementActuel = null;

        // ==========================================
        // CHAMPS DE SAISIE DES PROJETS
        // ==========================================

        // Champ permettant de saisir le nom du projet.
        private TextBox txtNomProjet = new TextBox();

        // ==========================================
        // CHAMPS DE SAISIE DES EMPLOYÉS-PROJETS
        // ==========================================

        // Permet de sélectionner un employé.
        private ComboBox cbEmploye = new ComboBox();

        // Permet de sélectionner un projet.
        private ComboBox cbProjet = new ComboBox();

        // Permet de sélectionner un rôle.
        private ComboBox cbRole = new ComboBox();

        // Champ permettant de sélectionner la date de début.
        private DateTimePicker dtpDateDebut = new DateTimePicker();

        // Champ permettant de sélectionner la date de fin.
        private DateTimePicker dtpDateFin = new DateTimePicker();

        // ==========================================
        // CHAMPS DE SAISIE DES RÔLES
        // ==========================================

        // Champ permettant de saisir le nom du rôle.
        private TextBox txtNomRole = new TextBox();


        // Permet à Form1 de récupérer le nom du département saisi.
        public string NomDepartement
        {
            get
            {
                return txtNomDepartement.Text.Trim();
            }
        }


        // ==========================================
        // 2. CONSTRUCTEURS
        // ==========================================

        public FormSaisie()
        {
            InitializeComponent();

            // Corrige l'ordre d'affichage du tableau.
            tlpChamps.BringToFront();
        }

        public FormSaisie(string table) : this()
        {
            // Mémorise la table sélectionnée.
            tableActuelle = table;

            // Affiche le titre du formulaire.
            lblTitre.Text = "Ajouter : " + tableActuelle;

            // Génère les champs de saisie.
            GenererChamps();

            // Charge les départements pour les employés.
            if (tableActuelle == "employes")
            {
                Shown += async (sender, e) =>
                    await ChargerDepartementsAsync();
            }

            // Charge les listes pour les associations.
            else if (tableActuelle == "employes_projets")
            {
                Shown += async (sender, e) =>
                    await ChargerEmployesProjetsAsync();
            }
        }
        // Constructeur permettant de modifier une association.
        public FormSaisie(EmployeProjet association)
            : this("employes_projets")
        {
            // Modifie le titre du formulaire.
            lblTitre.Text = "Modifier : Employé - Projet";

            // Mémorise l'association actuelle.
            associationActuelle = association;

            // Protège les deux champs de la clé primaire.
            cbEmploye.Enabled = false;
            cbProjet.Enabled = false;

            // Modifie le texte du bouton.
            btnValider.Text = "Valider";
        }

        // Constructeur permettant de modifier un département existant.
        public FormSaisie(Departement departement)
            : this("departements")
        {
            // Modifier le titre du formulaire.
            lblTitre.Text = "Modifier : Département";

            // Afficher l'identifiant actuel du département.
            txtIdDepartement.Text = departement.IdDepartement.ToString();

            // Empêcher la modification de l'identifiant.
            txtIdDepartement.ReadOnly = true;

            // Afficher le nom actuel du département.
            txtNomDepartement.Text = departement.NomDepartement;

            // Modifier le texte du bouton de validation.
            btnValider.Text = "Valider";
        }

        // Constructeur permettant de modifier un employé existant.
        public FormSaisie(Employe employe) : this("employes")
        {
            // Modifie le titre du formulaire.
            lblTitre.Text = "Modifier : Employé";

            // Affiche et protège l'identifiant.
            txtIdEmploye.Text = employe.IdEmploye.ToString();
            txtIdEmploye.ReadOnly = true;

            // Affiche le prénom et le nom.
            txtPrenom.Text = employe.Prenom;
            txtNom.Text = employe.Nom;

            // Affiche la date d'embauche.
            dtpDateEmbauche.Value =
                employe.DateEmbauche.ToDateTime(TimeOnly.MinValue);

            // Vérifie si une date de fin d'emploi existe.
            if (employe.DateFinEmploi.HasValue)
            {
                dtpDateFinEmploi.Value =
                    employe.DateFinEmploi.Value.ToDateTime(TimeOnly.MinValue);

                dtpDateFinEmploi.Checked = true;
            }
            else
            {
                dtpDateFinEmploi.Checked = false;
            }

            // Vérifie si un salaire existe.
            chkSalaire.Checked = employe.Salaire.HasValue;

            // Affiche le salaire.
            nudSalaire.Value = employe.Salaire ?? 0;

            // Active le salaire si nécessaire.
            nudSalaire.Enabled = chkSalaire.Checked;

            // Mémorise le département actuel de l'employé.
            idDepartementActuel = employe.IdDepartement;

            // Modifie le texte du bouton.
            btnValider.Text = "Valider";
        }
        // Constructeur permettant de modifier un projet existant.
        public FormSaisie(Projet projet)
            : this("projets")
        {
            // Modifie le titre du formulaire.
            lblTitre.Text = "Modifier : Projet";

            // Affiche et protège l'identifiant.
            txtIdProjet.Text = projet.IdProjet.ToString();
            txtIdProjet.ReadOnly = true;

            // Affiche le nom du projet.
            txtNomProjet.Text = projet.NomProjet;

            // Affiche la date de début.
            dtpDateDebut.Value =
                projet.DateDebut.ToDateTime(TimeOnly.MinValue);

            // Vérifie si une date de fin existe.
            if (projet.DateFin.HasValue)
            {
                dtpDateFin.Value =
                    projet.DateFin.Value.ToDateTime(TimeOnly.MinValue);

                dtpDateFin.Checked = true;
            }
            else
            {
                dtpDateFin.Checked = false;
            }

            // Modifie le texte du bouton.
            btnValider.Text = "Valider";
        }
        // Constructeur permettant de modifier un rôle existant.
        public FormSaisie(Role role)
            : this("roles")
        {
            // Modifie le titre du formulaire.
            lblTitre.Text = "Modifier : Rôle";

            // Affiche et protège l'identifiant.
            txtIdRole.Text = role.IdRole.ToString();
            txtIdRole.ReadOnly = true;

            // Affiche le nom du rôle.
            txtNomRole.Text = role.NomRole;

            // Modifie le texte du bouton.
            btnValider.Text = "Valider";
        }

        // ==========================================
        // 3. GENERATION DES CHAMPS DE SAISIE
        // ==========================================

        private void AjouterChamp(string titre, Control champ)
        {
            // Récupère le numéro de la prochaine ligne.
            int ligne = tlpChamps.RowCount;

            // Ajoute une nouvelle ligne au tableau.
            tlpChamps.RowCount++;

            // Définit la hauteur de la ligne.
            tlpChamps.RowStyles.Insert(
                ligne, new RowStyle(SizeType.Absolute, 45));

            // Crée le Label.
            Label etiquette = new Label();

            // Définit le texte du Label.
            etiquette.Text = titre;

            // Adapte automatiquement la taille du Label.
            etiquette.AutoSize = true;

            // Positionne le Label en haut à gauche.
            etiquette.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // Aligne le texte à gauche.
            etiquette.TextAlign = ContentAlignment.MiddleLeft;

            // Adapte la largeur du champ de saisie.
            champ.Dock = DockStyle.Fill;

            // Ajoute le Label dans la première colonne.
            tlpChamps.Controls.Add(etiquette, 0, ligne);

            // Ajoute le champ dans la deuxième colonne.
            tlpChamps.Controls.Add(champ, 1, ligne);
        }

        private void ConfigurerChampsEmployes()
        {
            // Limite le prénom à 255 caractères.
            txtPrenom.MaxLength = 255;

            // Limite le nom à 255 caractères.
            txtNom.MaxLength = 255;

            // Configure la date d'embauche.
            dtpDateEmbauche.Format = DateTimePickerFormat.Short;
            dtpDateEmbauche.Value = DateTime.Today;

            // Configure la date de fin d'emploi.
            dtpDateFinEmploi.Format = DateTimePickerFormat.Short;

            // Affiche une case à cocher pour rendre la date facultative.
            dtpDateFinEmploi.ShowCheckBox = true;

            // La date de fin d'emploi est absente par défaut.
            dtpDateFinEmploi.Checked = false;

            // Empêche la saisie manuelle d'un département.
            cbDepartement.DropDownStyle = ComboBoxStyle.DropDownList;

            // Configure le salaire avec deux chiffres après la virgule.
            nudSalaire.DecimalPlaces = 2;

            // Définit le salaire minimum.
            nudSalaire.Minimum = 0;

            // Définit le salaire maximum selon NUMERIC(12,2).
            nudSalaire.Maximum = 9999999999.99m;

            // Affiche le séparateur des milliers.
            nudSalaire.ThousandsSeparator = true;

            // Désactive la saisie du salaire par défaut.
            nudSalaire.Enabled = false;

            // Configure la case à cocher du salaire.
            chkSalaire.Text = "Renseigner le salaire";
            chkSalaire.AutoSize = true;
            chkSalaire.Checked = false;

            // Active le champ salaire lorsque la case est cochée.
            chkSalaire.CheckedChanged += (sender, e) =>
            {
                nudSalaire.Enabled = chkSalaire.Checked;
            };
        }

        private void ConfigurerChampsProjets()
        {
            // Limite le nom du projet à 255 caractères.
            txtNomProjet.MaxLength = 255;

            // Configure le format de la date de début.
            dtpDateDebut.Format = DateTimePickerFormat.Short;

            // Utilise la date du jour par défaut.
            dtpDateDebut.Value = DateTime.Today;

            // Configure le format de la date de fin.
            dtpDateFin.Format = DateTimePickerFormat.Short;

            // Utilise la date du jour par défaut.
            dtpDateFin.Value = DateTime.Today;

            // Affiche une case à cocher pour rendre
            // la date de fin facultative.
            dtpDateFin.ShowCheckBox = true;

            // Décoche la date de fin par défaut.
            dtpDateFin.Checked = false;
        }

        // Configure les champs de saisie des rôles.
        private void ConfigurerChampsRoles()
        {
            // Limite le nom du rôle à 255 caractères.
            txtNomRole.MaxLength = 255;
        }

        private void ConfigurerChampsEmployesProjets()
        {
            // Empêche la saisie manuelle d'un employé.
            cbEmploye.DropDownStyle = ComboBoxStyle.DropDownList;

            // Empêche la saisie manuelle d'un projet.
            cbProjet.DropDownStyle = ComboBoxStyle.DropDownList;

            // Empêche la saisie manuelle d'un rôle.
            cbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private async Task ChargerDepartementsAsync()
        {
            try
            {
                // Désactive la liste pendant le chargement.
                cbDepartement.Enabled = false;
                btnValider.Enabled = false;

                // Prépare les options de connexion.
                var options =
                    new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                // Ouvre le contexte de la base de données.
                using (var db = new ApplicationDbContext(options))
                {
                    // Récupère les départements par ordre alphabétique.
                    var departements = await db.Departements
                        .AsNoTracking()
                        .OrderBy(d => d.NomDepartement)
                        .ToListAsync();

                    // Ajoute une option pour les employés sans département.
                    departements.Insert(0, new Departement
                    {
                        IdDepartement = 0,
                        NomDepartement = "Sans département"
                    });

                    // Indique le texte visible dans la liste.
                    cbDepartement.DisplayMember = "NomDepartement";

                    // Indique la valeur associée à chaque département.
                    cbDepartement.ValueMember = "IdDepartement";

                    // Remplit la liste déroulante.
                    cbDepartement.DataSource = departements;

                    // Sélectionne le département actuel de l'employé.
                    cbDepartement.SelectedValue = idDepartementActuel ?? 0;

                    // Sélectionne "Sans département" si nécessaire.
                    if (cbDepartement.SelectedIndex == -1)
                    {
                        cbDepartement.SelectedIndex = 0;
                    }

                    // Autorise la validation après le chargement.
                    btnValider.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                // Informe l'utilisateur en cas d'erreur.
                MessageBox.Show(
                    ex.Message,
                    "Erreur de chargement des départements",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                // Réactive la liste déroulante.
                cbDepartement.Enabled = true;
            }
        }

        // Charge les employés, les projets et les rôles.
        private async Task ChargerEmployesProjetsAsync()
        {
            try
            {
                // Désactive les contrôles pendant le chargement.
                cbEmploye.Enabled = false;
                cbProjet.Enabled = false;
                cbRole.Enabled = false;
                btnValider.Enabled = false;

                // Prépare les options de connexion.
                var options =
                    new DbContextOptionsBuilder<ApplicationDbContext>()
                    .Options;

                // Ouvre le contexte de la base de données.
                using (var db = new ApplicationDbContext(options))
                {
                    // ==========================================
                    // CHARGEMENT DES EMPLOYÉS
                    // ==========================================

                    // Récupère les employés par ordre alphabétique.
                    var employes = await db.Employes
                        .AsNoTracking()
                        .OrderBy(e => e.Nom)
                        .ThenBy(e => e.Prenom)
                        .Select(e => new
                        {
                            e.IdEmploye,

                            // Combine l'identifiant, le prénom et le nom.
                            NomComplet = e.IdEmploye + " - " +
                                         e.Prenom + " " + e.Nom
                        })
                        .ToListAsync();

                    // Configure la liste des employés.
                    cbEmploye.DisplayMember = "NomComplet";
                    cbEmploye.ValueMember = "IdEmploye";
                    cbEmploye.DataSource = employes;

                    // Aucun employé sélectionné par défaut.
                    cbEmploye.SelectedIndex = -1;


                    // ==========================================
                    // CHARGEMENT DES PROJETS
                    // ==========================================

                    // Récupère les projets par ordre alphabétique.
                    var projets = await db.Projets
                        .AsNoTracking()
                        .OrderBy(p => p.NomProjet)
                        .ToListAsync();

                    // Configure la liste des projets.
                    cbProjet.DisplayMember = "NomProjet";
                    cbProjet.ValueMember = "IdProjet";
                    cbProjet.DataSource = projets;

                    // Aucun projet sélectionné par défaut.
                    cbProjet.SelectedIndex = -1;


                    // ==========================================
                    // CHARGEMENT DES RÔLES
                    // ==========================================

                    // Récupère les rôles par ordre alphabétique.
                    var roles = await db.Roles
                        .AsNoTracking()
                        .OrderBy(r => r.NomRole)
                        .ToListAsync();

                    // Configure la liste des rôles.
                    cbRole.DisplayMember = "NomRole";
                    cbRole.ValueMember = "IdRole";
                    cbRole.DataSource = roles;

                    // Aucun rôle sélectionné par défaut.
                    cbRole.SelectedIndex = -1;


                    // ==========================================
                    // PRÉSÉLECTION POUR LA MODIFICATION
                    // ==========================================

                    // Vérifie si une association est en modification.
                    if (associationActuelle != null)
                    {
                        // Sélectionne l'employé actuel.
                        cbEmploye.SelectedValue =
                            associationActuelle.IdEmploye;

                        // Sélectionne le projet actuel.
                        cbProjet.SelectedValue =
                            associationActuelle.IdProjet;

                        // Sélectionne le rôle actuel.
                        cbRole.SelectedValue =
                            associationActuelle.IdRole;

                        // Vérifie que les informations existent toujours.
                        if (cbEmploye.SelectedIndex == -1 ||
                            cbProjet.SelectedIndex == -1 ||
                            cbRole.SelectedIndex == -1)
                        {
                            throw new InvalidOperationException(
                                "Les informations de l'association sont introuvables.");
                        }
                    }

                    // Autorise la validation.
                    btnValider.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                // Empêche la validation en cas d'erreur.
                btnValider.Enabled = false;

                // Affiche les erreurs de chargement.
                MessageBox.Show(
                    ex.Message,
                    "Erreur de chargement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                // Réactive les listes déroulantes autorisées.
                cbEmploye.Enabled = associationActuelle == null;
                cbProjet.Enabled = associationActuelle == null;
                cbRole.Enabled = true;
            }
        }

        private void GenererChamps()
        {
            // Vide le tableau des champs de saisie.
            tlpChamps.Controls.Clear();

            // Supprime les anciennes configurations des lignes.
            tlpChamps.RowStyles.Clear();

            // Réinitialise le nombre de lignes.
            tlpChamps.RowCount = 0;

            // Vérifie la table sélectionnée.
            switch (tableActuelle)
            {
                case "departements":

                    // Crée le champ de l'identifiant.
                    TextBox txtIdentifiant = new TextBox();

                    // L'identifiant sera généré par PostgreSQL.
                    txtIdentifiant.Text = "Automatique";

                    // Empêche la modification de l'identifiant.
                    txtIdentifiant.ReadOnly = true;

                    // Limite le nom à 255 caractères.
                    txtNomDepartement.MaxLength = 255;

                    // Ajoute les deux champs au formulaire.
                    AjouterChamp("Identifiant :", txtIdentifiant);
                    AjouterChamp("Nom du département :", txtNomDepartement);

                    // Afficher un identifiant automatique lors de l'ajout.
                    txtIdDepartement.Text = "Automatique";

                    // Empêcher la modification de la clé primaire.
                    txtIdDepartement.ReadOnly = true;

                    break;

                case "employes":

                    // Configure les contrôles des employés.
                    ConfigurerChampsEmployes();

                    // Configure le champ de l'identifiant automatique.
                    txtIdEmploye.Text = "Automatique";
                    txtIdEmploye.ReadOnly = true;

                    // Ajoute les différents champs au formulaire.
                    AjouterChamp("Identifiant :", txtIdEmploye);

                    AjouterChamp("Prénom :", txtPrenom);

                    AjouterChamp("Nom :", txtNom);

                    AjouterChamp("Date d'embauche :", dtpDateEmbauche);

                    AjouterChamp("Date de fin d'emploi :", dtpDateFinEmploi);

                    AjouterChamp("Département :", cbDepartement);

                    AjouterChamp("Salaire facultatif :", chkSalaire);

                    AjouterChamp("Salaire :", nudSalaire);

                    break;

                case "projets":

                    // Configure les contrôles des projets.
                    ConfigurerChampsProjets();

                    // Crée le champ de l'identifiant.
                    TextBox txtIdProjet = new TextBox();

                    // Indique que l'identifiant sera généré automatiquement.
                    txtIdProjet.Text = "Automatique";

                    // Empêche la modification de l'identifiant.
                    txtIdProjet.ReadOnly = true;

                    // Ajoute les champs dans le formulaire.
                    AjouterChamp("Identifiant :", txtIdProjet);

                    AjouterChamp("Nom du projet :", txtNomProjet);

                    AjouterChamp("Date de début :", dtpDateDebut);

                    AjouterChamp("Date de fin :", dtpDateFin);

                    break;

                case "roles":

                    // Configure les contrôles des rôles.
                    ConfigurerChampsRoles();

                    // Crée le champ de l'identifiant.
                    TextBox txtIdRole = new TextBox();

                    // Indique que l'identifiant sera automatique.
                    txtIdRole.Text = "Automatique";

                    // Empêche la modification de la clé primaire.
                    txtIdRole.ReadOnly = true;

                    // Ajoute les champs dans le formulaire.
                    AjouterChamp("Identifiant :", txtIdRole);

                    AjouterChamp("Nom du rôle :", txtNomRole);

                    break;

                case "employes_projets":

                    // Configure les listes déroulantes.
                    ConfigurerChampsEmployesProjets();

                    // Ajoute la liste des employés.
                    AjouterChamp("Employé :", cbEmploye);

                    // Ajoute la liste des projets.
                    AjouterChamp("Projet :", cbProjet);

                    // Ajoute la liste des rôles.
                    AjouterChamp("Rôle :", cbRole);

                    break;
            }
        }

        private bool ValiderEmploye()
        {
            // Vérifie que le prénom est renseigné.
            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show(
                    "Veuillez saisir le prénom.",
                    "Champ obligatoire",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPrenom.Focus();
                return false;
            }

            // Vérifie que le nom est renseigné.
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show(
                    "Veuillez saisir le nom.",
                    "Champ obligatoire",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtNom.Focus();
                return false;
            }

            // Vérifie la cohérence des dates.
            if (dtpDateFinEmploi.Checked &&
                dtpDateFinEmploi.Value.Date < dtpDateEmbauche.Value.Date)
            {
                MessageBox.Show(
                    "La date de fin d'emploi ne peut pas être " +
                    "antérieure à la date d'embauche.",
                    "Date incorrecte",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                dtpDateFinEmploi.Focus();
                return false;
            }

            // Vérifie qu'un élément de la liste est sélectionné.
            if (cbDepartement.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un département ou Sans département.",
                    "Sélection obligatoire",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cbDepartement.Focus();
                return false;
            }

            // Toutes les vérifications sont réussies.
            return true;
        }

        private bool ValiderProjet()
        {
            // Vérifie que le nom du projet est renseigné.
            if (string.IsNullOrWhiteSpace(txtNomProjet.Text))
            {
                MessageBox.Show(
                    "Veuillez saisir le nom du projet.",
                    "Champ obligatoire",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtNomProjet.Focus();

                return false;
            }

            // Vérifie la cohérence des dates du projet.
            if (dtpDateFin.Checked &&
                dtpDateFin.Value.Date < dtpDateDebut.Value.Date)
            {
                MessageBox.Show(
                    "La date de fin ne peut pas être antérieure " +
                    "à la date de début du projet.",
                    "Date incorrecte",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                dtpDateFin.Focus();

                return false;
            }

            // Toutes les informations sont valides.
            return true;
        }

        private bool ValiderRole()
        {
            // Vérifie que le nom du rôle est renseigné.
            if (string.IsNullOrWhiteSpace(txtNomRole.Text))
            {
                // Informe l'utilisateur.
                MessageBox.Show(
                    "Veuillez saisir le nom du rôle.",
                    "Champ obligatoire",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                // Replace le curseur dans le champ de saisie.
                txtNomRole.Focus();

                // Indique que la validation a échoué.
                return false;
            }

            // Toutes les informations sont valides.
            return true;
        }

        // Vérifie les informations de l'association Employé-Projet.
        private bool ValiderEmployeProjet()
        {
            // Vérifie qu'un employé valide est sélectionné.
            if (!(cbEmploye.SelectedValue is int))
            {
                MessageBox.Show(
                    "Veuillez sélectionner un employé.",
                    "Sélection obligatoire",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cbEmploye.Focus();
                return false;
            }

            // Vérifie qu'un projet valide est sélectionné.
            if (!(cbProjet.SelectedValue is int))
            {
                MessageBox.Show(
                    "Veuillez sélectionner un projet.",
                    "Sélection obligatoire",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cbProjet.Focus();
                return false;
            }

            // Vérifie qu'un rôle valide est sélectionné.
            if (!(cbRole.SelectedValue is int))
            {
                MessageBox.Show(
                    "Veuillez sélectionner un rôle.",
                    "Sélection obligatoire",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cbRole.Focus();
                return false;
            }

            // Toutes les sélections sont valides.
            return true;
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            // VALIDATION DES DÉPARTEMENTS

            if (tableActuelle == "departements")
            {
                // Vérifie que le nom du département est renseigné.
                if (string.IsNullOrWhiteSpace(txtNomDepartement.Text))
                {
                    MessageBox.Show(
                        "Veuillez saisir le nom du département.",
                        "Champ obligatoire",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtNomDepartement.Focus();
                    return;
                }

                // Confirme la validation.
                DialogResult = DialogResult.OK;

                // Ferme le formulaire.
                Close();
            }

            // VALIDATION DES EMPLOYÉS

            else if (tableActuelle == "employes")
            {
                // Vérifie les informations saisies.
                if (!ValiderEmploye())
                {
                    return;
                }

                // Confirme la validation.
                DialogResult = DialogResult.OK;

                // Ferme le formulaire.
                Close();
            }

            // VALIDATION DES PROJETS

            else if (tableActuelle == "projets")
            {
                // Vérifie les informations du projet.
                if (!ValiderProjet())
                {
                    return;
                }

                // Confirme la validation du formulaire.
                DialogResult = DialogResult.OK;

                // Ferme le formulaire.
                Close();
            }

            // ==========================================
            // VALIDATION DES RÔLES
            // ==========================================

            else if (tableActuelle == "roles")
            {
                // Vérifie les informations du rôle.
                if (!ValiderRole())
                {
                    return;
                }

                // Confirme la validation du formulaire.
                DialogResult = DialogResult.OK;

                // Ferme le formulaire.
                Close();
            }

            // ==========================================
            // VALIDATION DES EMPLOYÉS-PROJETS
            // ==========================================

            else if (tableActuelle == "employes_projets")
            {
                // Vérifie les trois sélections.
                if (!ValiderEmployeProjet())
                {
                    return;
                }

                // Confirme la validation du formulaire.
                DialogResult = DialogResult.OK;

                // Ferme le formulaire.
                Close();
            }
        }

        public Employe RecupererEmploye()
        {
            // Récupère l'identifiant du département sélectionné.
            int idDepartement = cbDepartement.SelectedValue is int id
                ? id
                : throw new InvalidOperationException(
                    "Le département sélectionné est invalide.");

            // Crée un objet Employe avec les informations saisies.
            Employe employe = new Employe
            {
                // Récupère le prénom sans les espaces inutiles.
                Prenom = txtPrenom.Text.Trim(),

                // Récupère le nom sans les espaces inutiles.
                Nom = txtNom.Text.Trim(),

                // Convertit la date d'embauche en DateOnly.
                DateEmbauche = DateOnly.FromDateTime(
                    dtpDateEmbauche.Value),

                // Récupère la date de fin uniquement si elle est cochée.
                DateFinEmploi = dtpDateFinEmploi.Checked
                    ? DateOnly.FromDateTime(dtpDateFinEmploi.Value)
                    : null,

                // Utilise null si aucun département n'est sélectionné.
                IdDepartement = idDepartement == 0
                    ? null
                    : idDepartement,

                // Récupère le salaire uniquement si la case est cochée.
                Salaire = chkSalaire.Checked
                    ? nudSalaire.Value
                    : null
            };

            // Retourne l'employé créé.
            return employe;
        }

        // Récupère les informations saisies dans le formulaire.
        public Projet RecupererProjet()
        {
            // Crée un nouvel objet Projet.
            Projet projet = new Projet
            {
                // Récupère le nom du projet.
                NomProjet = txtNomProjet.Text.Trim(),

                // Récupère la date de début.
                DateDebut = DateOnly.FromDateTime(dtpDateDebut.Value),

                // Récupère la date de fin si elle est cochée.
                DateFin = dtpDateFin.Checked
                    ? DateOnly.FromDateTime(dtpDateFin.Value)
                    : null
            };

            // Retourne le projet créé.
            return projet;
        }

        // Récupère les informations du rôle saisies dans le formulaire.
        public Role RecupererRole()
        {
            // Crée un nouvel objet Role.
            Role role = new Role
            {
                // Récupère le nom sans les espaces inutiles.
                NomRole = txtNomRole.Text.Trim()
            };

            // Retourne le rôle créé.
            return role;
        }
        // Récupère les informations de l'association Employé-Projet.
        public EmployeProjet RecupererEmployeProjet()
        {
            // Crée un nouvel objet EmployeProjet.
            EmployeProjet employeProjet = new EmployeProjet
            {
                // Récupère l'identifiant de l'employé sélectionné.
                IdEmploye = (int)cbEmploye.SelectedValue!,

                // Récupère l'identifiant du projet sélectionné.
                IdProjet = (int)cbProjet.SelectedValue!,

                // Récupère l'identifiant du rôle sélectionné.
                IdRole = (int)cbRole.SelectedValue!
            };

            // Retourne l'association créée.
            return employeProjet;
        }

    }
}