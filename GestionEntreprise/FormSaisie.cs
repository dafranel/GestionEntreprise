using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.Windows.Forms;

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
            // Récupère le nom de la table sélectionnée.
            tableActuelle = table;

            // Modifie le titre du formulaire.
            lblTitre.Text = "Ajouter : " + tableActuelle;

            // Génère automatiquement les champs de saisie.
            GenererChamps();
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
            tlpChamps.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            // Crée le Label.
            Label etiquette = new Label();

            // Définit le texte du Label.
            etiquette.Text = titre;

            // Occupe toute la cellule.
            etiquette.Dock = DockStyle.Fill;

            // Aligne le texte à gauche et au centre.
            etiquette.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Adapte la largeur du champ de saisie.
            champ.Dock = DockStyle.Fill;

            // Ajoute le Label dans la première colonne.
            tlpChamps.Controls.Add(etiquette, 0, ligne);

            // Ajoute le champ dans la deuxième colonne.
            tlpChamps.Controls.Add(champ, 1, ligne);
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

                    break;
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            // Vérifie la table sélectionnée.
            if (tableActuelle == "departements")
            {
                // Vérifie que le nom du département n'est pas vide.
                if (string.IsNullOrWhiteSpace(txtNomDepartement.Text))
                {
                    // Affiche un message d'avertissement.
                    MessageBox.Show(
                        "Veuillez saisir le nom du département.",
                        "Champ obligatoire",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    // Replace le curseur dans le champ de saisie.
                    txtNomDepartement.Focus();

                    // Empêche la fermeture du formulaire.
                    return;
                }

                // Confirme que la saisie est valide.
                DialogResult = DialogResult.OK;

                // Ferme le formulaire.
                Close();
            }
        }
    }
}