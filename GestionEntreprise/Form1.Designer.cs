namespace GestionEntreprise
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlMenu = new Panel();
            btnRelationProjetsRoles = new Button();
            btnEmployesDepartements = new Button();
            btnRelationEmployesProjets = new Button();
            label1 = new Label();
            btnEmployesProjets = new Button();
            btnRole = new Button();
            btnProjet = new Button();
            btnEmployes = new Button();
            btnDepartements = new Button();
            lblTables = new Label();
            lblNomBase = new Label();
            lblBaseDonnees = new Label();
            btnEnregistrer = new Button();
            btnSupprimer = new Button();
            btnModifier = new Button();
            btnAjouter = new Button();
            dgvDonnees = new DataGridView();
            panel1 = new Panel();
            panel2 = new Panel();
            lblChargement = new Label();
            prgChargement = new ProgressBar();
            lblEnregistrement = new Label();
            btnSuivant = new Button();
            btnDernierBloc = new Button();
            btnBlocSuivant = new Button();
            btnBlocPrecedent = new Button();
            btnPrecedent = new Button();
            btnPremierBloc = new Button();
            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonnees).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.MidnightBlue;
            pnlMenu.Controls.Add(btnRelationProjetsRoles);
            pnlMenu.Controls.Add(btnEmployesDepartements);
            pnlMenu.Controls.Add(btnRelationEmployesProjets);
            pnlMenu.Controls.Add(label1);
            pnlMenu.Controls.Add(btnEmployesProjets);
            pnlMenu.Controls.Add(btnRole);
            pnlMenu.Controls.Add(btnProjet);
            pnlMenu.Controls.Add(btnEmployes);
            pnlMenu.Controls.Add(btnDepartements);
            pnlMenu.Controls.Add(lblTables);
            pnlMenu.Controls.Add(lblNomBase);
            pnlMenu.Controls.Add(lblBaseDonnees);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Padding = new Padding(10);
            pnlMenu.Size = new Size(300, 917);
            pnlMenu.TabIndex = 0;
            // 
            // btnRelationProjetsRoles
            // 
            btnRelationProjetsRoles.BackColor = Color.Linen;
            btnRelationProjetsRoles.FlatStyle = FlatStyle.Flat;
            btnRelationProjetsRoles.ForeColor = Color.MidnightBlue;
            btnRelationProjetsRoles.Location = new Point(15, 637);
            btnRelationProjetsRoles.Name = "btnRelationProjetsRoles";
            btnRelationProjetsRoles.Size = new Size(247, 43);
            btnRelationProjetsRoles.TabIndex = 11;
            btnRelationProjetsRoles.Text = "Projets / Roles";
            btnRelationProjetsRoles.UseVisualStyleBackColor = false;
            btnRelationProjetsRoles.Click += btnRelationProjetsRoles_Click_1;
            // 
            // btnEmployesDepartements
            // 
            btnEmployesDepartements.BackColor = Color.Linen;
            btnEmployesDepartements.FlatStyle = FlatStyle.Flat;
            btnEmployesDepartements.ForeColor = Color.MidnightBlue;
            btnEmployesDepartements.Location = new Point(15, 516);
            btnEmployesDepartements.Name = "btnEmployesDepartements";
            btnEmployesDepartements.Size = new Size(247, 43);
            btnEmployesDepartements.TabIndex = 10;
            btnEmployesDepartements.Text = "Employés / Départements";
            btnEmployesDepartements.TextAlign = ContentAlignment.MiddleLeft;
            btnEmployesDepartements.UseVisualStyleBackColor = false;
            btnEmployesDepartements.Click += btnEmployesDepartements_Click_1;
            // 
            // btnRelationEmployesProjets
            // 
            btnRelationEmployesProjets.BackColor = Color.Linen;
            btnRelationEmployesProjets.FlatStyle = FlatStyle.Flat;
            btnRelationEmployesProjets.ForeColor = Color.MidnightBlue;
            btnRelationEmployesProjets.Location = new Point(15, 576);
            btnRelationEmployesProjets.Name = "btnRelationEmployesProjets";
            btnRelationEmployesProjets.Size = new Size(247, 43);
            btnRelationEmployesProjets.TabIndex = 9;
            btnRelationEmployesProjets.Text = "Employés / projets";
            btnRelationEmployesProjets.UseVisualStyleBackColor = false;
            btnRelationEmployesProjets.Click += btnRelationEmployesProjets_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 186);
            label1.ForeColor = Color.PeachPuff;
            label1.Location = new Point(12, 473);
            label1.Name = "label1";
            label1.Size = new Size(123, 30);
            label1.TabIndex = 8;
            label1.Text = "RELATIONS";
            // 
            // btnEmployesProjets
            // 
            btnEmployesProjets.BackColor = Color.Linen;
            btnEmployesProjets.FlatStyle = FlatStyle.Flat;
            btnEmployesProjets.ForeColor = Color.MediumBlue;
            btnEmployesProjets.Location = new Point(27, 405);
            btnEmployesProjets.Name = "btnEmployesProjets";
            btnEmployesProjets.Size = new Size(176, 43);
            btnEmployesProjets.TabIndex = 7;
            btnEmployesProjets.Text = "Employes-Projets";
            btnEmployesProjets.UseVisualStyleBackColor = false;
            btnEmployesProjets.Click += btnEmployesProjets_Click;
            // 
            // btnRole
            // 
            btnRole.BackColor = Color.Linen;
            btnRole.FlatStyle = FlatStyle.Flat;
            btnRole.ForeColor = Color.MediumBlue;
            btnRole.Location = new Point(27, 333);
            btnRole.Name = "btnRole";
            btnRole.Size = new Size(176, 43);
            btnRole.TabIndex = 6;
            btnRole.Text = "Roles";
            btnRole.UseVisualStyleBackColor = false;
            btnRole.Click += btnRole_Click;
            // 
            // btnProjet
            // 
            btnProjet.BackColor = Color.Linen;
            btnProjet.FlatStyle = FlatStyle.Flat;
            btnProjet.ForeColor = Color.MediumBlue;
            btnProjet.Location = new Point(27, 274);
            btnProjet.Name = "btnProjet";
            btnProjet.Size = new Size(176, 43);
            btnProjet.TabIndex = 5;
            btnProjet.Text = "Projets";
            btnProjet.UseVisualStyleBackColor = false;
            btnProjet.Click += btnProjet_Click;
            // 
            // btnEmployes
            // 
            btnEmployes.BackColor = Color.Linen;
            btnEmployes.FlatStyle = FlatStyle.Flat;
            btnEmployes.ForeColor = Color.DarkBlue;
            btnEmployes.Location = new Point(27, 213);
            btnEmployes.Name = "btnEmployes";
            btnEmployes.Size = new Size(176, 43);
            btnEmployes.TabIndex = 4;
            btnEmployes.Text = "Employés";
            btnEmployes.UseVisualStyleBackColor = false;
            btnEmployes.Click += btnEmployes_Click;
            // 
            // btnDepartements
            // 
            btnDepartements.BackColor = Color.Linen;
            btnDepartements.FlatStyle = FlatStyle.Flat;
            btnDepartements.ForeColor = Color.MidnightBlue;
            btnDepartements.Location = new Point(27, 151);
            btnDepartements.Name = "btnDepartements";
            btnDepartements.Size = new Size(176, 43);
            btnDepartements.TabIndex = 3;
            btnDepartements.Text = "Départements";
            btnDepartements.UseVisualStyleBackColor = false;
            btnDepartements.Click += btnDepartements_Click;
            // 
            // lblTables
            // 
            lblTables.AutoSize = true;
            lblTables.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 186);
            lblTables.ForeColor = Color.PeachPuff;
            lblTables.Location = new Point(15, 98);
            lblTables.Name = "lblTables";
            lblTables.Size = new Size(83, 30);
            lblTables.TabIndex = 2;
            lblTables.Text = "TABLES";
            // 
            // lblNomBase
            // 
            lblNomBase.AutoSize = true;
            lblNomBase.BackColor = Color.Transparent;
            lblNomBase.ForeColor = Color.PeachPuff;
            lblNomBase.Location = new Point(15, 50);
            lblNomBase.Name = "lblNomBase";
            lblNomBase.Size = new Size(218, 28);
            lblNomBase.TabIndex = 1;
            lblNomBase.Text = "PostgreSQL - Entreprise";
            // 
            // lblBaseDonnees
            // 
            lblBaseDonnees.AutoSize = true;
            lblBaseDonnees.BackColor = Color.Transparent;
            lblBaseDonnees.ForeColor = Color.Linen;
            lblBaseDonnees.Location = new Point(15, 20);
            lblBaseDonnees.Name = "lblBaseDonnees";
            lblBaseDonnees.Size = new Size(181, 28);
            lblBaseDonnees.TabIndex = 0;
            lblBaseDonnees.Text = "BASE DE DONNÉES";
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.BackColor = Color.SpringGreen;
            btnEnregistrer.FlatStyle = FlatStyle.Flat;
            btnEnregistrer.ForeColor = Color.MidnightBlue;
            btnEnregistrer.Location = new Point(618, 16);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(176, 43);
            btnEnregistrer.TabIndex = 4;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = false;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.Firebrick;
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.ForeColor = Color.MidnightBlue;
            btnSupprimer.Location = new Point(423, 16);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(176, 43);
            btnSupprimer.TabIndex = 5;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.Snow;
            btnModifier.FlatStyle = FlatStyle.Flat;
            btnModifier.ForeColor = Color.MidnightBlue;
            btnModifier.Location = new Point(211, 16);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(176, 43);
            btnModifier.TabIndex = 6;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.SeaGreen;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.ForeColor = Color.MidnightBlue;
            btnAjouter.Location = new Point(15, 16);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(176, 43);
            btnAjouter.TabIndex = 7;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // dgvDonnees
            // 
            dgvDonnees.AllowUserToAddRows = false;
            dgvDonnees.AllowUserToDeleteRows = false;
            dgvDonnees.AllowUserToResizeColumns = false;
            dgvDonnees.AllowUserToResizeRows = false;
            dgvDonnees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonnees.BackgroundColor = Color.LightGray;
            dgvDonnees.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.MenuHighlight;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDonnees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDonnees.ColumnHeadersHeight = 35;
            dgvDonnees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDonnees.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDonnees.Dock = DockStyle.Fill;
            dgvDonnees.GridColor = SystemColors.Highlight;
            dgvDonnees.Location = new Point(300, 0);
            dgvDonnees.MultiSelect = false;
            dgvDonnees.Name = "dgvDonnees";
            dgvDonnees.ReadOnly = true;
            dgvDonnees.RowHeadersVisible = false;
            dgvDonnees.RowHeadersWidth = 62;
            dgvDonnees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonnees.Size = new Size(886, 917);
            dgvDonnees.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FloralWhite;
            panel1.Controls.Add(btnModifier);
            panel1.Controls.Add(btnSupprimer);
            panel1.Controls.Add(btnAjouter);
            panel1.Controls.Add(btnEnregistrer);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(300, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(886, 66);
            panel1.TabIndex = 9;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FloralWhite;
            panel2.Controls.Add(lblChargement);
            panel2.Controls.Add(prgChargement);
            panel2.Controls.Add(lblEnregistrement);
            panel2.Controls.Add(btnSuivant);
            panel2.Controls.Add(btnDernierBloc);
            panel2.Controls.Add(btnBlocSuivant);
            panel2.Controls.Add(btnBlocPrecedent);
            panel2.Controls.Add(btnPrecedent);
            panel2.Controls.Add(btnPremierBloc);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(300, 798);
            panel2.Name = "panel2";
            panel2.Size = new Size(886, 119);
            panel2.TabIndex = 10;
            // 
            // lblChargement
            // 
            lblChargement.AutoSize = true;
            lblChargement.ForeColor = Color.Navy;
            lblChargement.Location = new Point(516, 72);
            lblChargement.Name = "lblChargement";
            lblChargement.Size = new Size(131, 28);
            lblChargement.TabIndex = 8;
            lblChargement.Text = "Chargement...";
            // 
            // prgChargement
            // 
            prgChargement.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            prgChargement.Location = new Point(721, 72);
            prgChargement.Name = "prgChargement";
            prgChargement.Size = new Size(150, 34);
            prgChargement.Style = ProgressBarStyle.Marquee;
            prgChargement.TabIndex = 7;
            prgChargement.Visible = false;
            // 
            // lblEnregistrement
            // 
            lblEnregistrement.AutoSize = true;
            lblEnregistrement.ForeColor = Color.Navy;
            lblEnregistrement.Location = new Point(15, 72);
            lblEnregistrement.Name = "lblEnregistrement";
            lblEnregistrement.Size = new Size(166, 28);
            lblEnregistrement.TabIndex = 6;
            lblEnregistrement.Text = "enregistrements : ";
            // 
            // btnSuivant
            // 
            btnSuivant.ForeColor = Color.DarkBlue;
            btnSuivant.Location = new Point(423, 20);
            btnSuivant.Name = "btnSuivant";
            btnSuivant.Size = new Size(112, 34);
            btnSuivant.TabIndex = 5;
            btnSuivant.Text = ">";
            btnSuivant.UseVisualStyleBackColor = true;
            btnSuivant.Click += btnSuivant_Click;
            // 
            // btnDernierBloc
            // 
            btnDernierBloc.ForeColor = Color.MediumBlue;
            btnDernierBloc.Location = new Point(691, 20);
            btnDernierBloc.Name = "btnDernierBloc";
            btnDernierBloc.Size = new Size(112, 34);
            btnDernierBloc.TabIndex = 4;
            btnDernierBloc.Text = ">|";
            btnDernierBloc.UseVisualStyleBackColor = true;
            btnDernierBloc.Click += btnDernierBloc_Click;
            // 
            // btnBlocSuivant
            // 
            btnBlocSuivant.ForeColor = Color.DarkBlue;
            btnBlocSuivant.Location = new Point(557, 20);
            btnBlocSuivant.Name = "btnBlocSuivant";
            btnBlocSuivant.Size = new Size(112, 34);
            btnBlocSuivant.TabIndex = 3;
            btnBlocSuivant.Text = ">>";
            btnBlocSuivant.UseVisualStyleBackColor = true;
            btnBlocSuivant.Click += btnBlocSuivant_Click;
            // 
            // btnBlocPrecedent
            // 
            btnBlocPrecedent.ForeColor = Color.Navy;
            btnBlocPrecedent.Location = new Point(143, 20);
            btnBlocPrecedent.Name = "btnBlocPrecedent";
            btnBlocPrecedent.Size = new Size(112, 34);
            btnBlocPrecedent.TabIndex = 2;
            btnBlocPrecedent.Text = "<<";
            btnBlocPrecedent.UseVisualStyleBackColor = true;
            btnBlocPrecedent.Click += btnBlocPrecedent_Click;
            // 
            // btnPrecedent
            // 
            btnPrecedent.ForeColor = Color.DarkBlue;
            btnPrecedent.Location = new Point(275, 20);
            btnPrecedent.Name = "btnPrecedent";
            btnPrecedent.Size = new Size(112, 34);
            btnPrecedent.TabIndex = 1;
            btnPrecedent.Text = "<";
            btnPrecedent.UseVisualStyleBackColor = true;
            btnPrecedent.Click += btnPrecedent_Click;
            // 
            // btnPremierBloc
            // 
            btnPremierBloc.ForeColor = Color.Navy;
            btnPremierBloc.Location = new Point(15, 20);
            btnPremierBloc.Name = "btnPremierBloc";
            btnPremierBloc.Size = new Size(112, 34);
            btnPremierBloc.TabIndex = 0;
            btnPremierBloc.Text = "|<";
            btnPremierBloc.UseVisualStyleBackColor = true;
            btnPremierBloc.Click += btnPremierBloc_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Wheat;
            ClientSize = new Size(1186, 917);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dgvDonnees);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.White;
            MinimumSize = new Size(900, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion_Entreprise";
            WindowState = FormWindowState.Maximized;
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonnees).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblNomBase;
        private Label lblBaseDonnees;
        private Label lblTables;
        private Button btnDepartements;
        private Button btnEmployesProjets;
        private Button btnRole;
        private Button btnProjet;
        private Button btnEmployes;
        private Label label1;
        private Button btnEmployesDepartements;
        private Button btnRelationEmployesProjets;
        private Button btnRelationProjetsRoles;
        private Button btnRelationEmployes;
        private Button btnEnregistrer;
        private Button btnSupprimer;
        private Button btnModifier;
        private Button btnAjouter;
        private DataGridView dgvDonnees;
        private Panel panel1;
        private Panel panel2;
        private Button btnSuivant;
        private Button btnDernierBloc;
        private Button btnBlocSuivant;
        private Button btnBlocPrecedent;
        private Button btnPrecedent;
        private Button btnPremierBloc;
        private Label lblEnregistrement;
        private ProgressBar prgChargement;
        private Label lblChargement;
    }
}
