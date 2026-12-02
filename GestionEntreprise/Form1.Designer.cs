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
            pnlMenu = new Panel();
            lblBaseDonnees = new Label();
            lblNomBase = new Label();
            lblTables = new Label();
            btnDepartements = new Button();
            btnEmployes = new Button();
            btnProjet = new Button();
            btnRole = new Button();
            btnEmployesProjets = new Button();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.MediumSeaGreen;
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
            pnlMenu.Size = new Size(300, 694);
            pnlMenu.TabIndex = 0;
            // 
            // lblBaseDonnees
            // 
            lblBaseDonnees.AutoSize = true;
            lblBaseDonnees.BackColor = Color.Transparent;
            lblBaseDonnees.ForeColor = Color.Green;
            lblBaseDonnees.Location = new Point(15, 20);
            lblBaseDonnees.Name = "lblBaseDonnees";
            lblBaseDonnees.Size = new Size(181, 28);
            lblBaseDonnees.TabIndex = 0;
            lblBaseDonnees.Text = "BASE DE DONNÉES";
            // 
            // lblNomBase
            // 
            lblNomBase.AutoSize = true;
            lblNomBase.BackColor = Color.Transparent;
            lblNomBase.ForeColor = Color.Green;
            lblNomBase.Location = new Point(15, 50);
            lblNomBase.Name = "lblNomBase";
            lblNomBase.Size = new Size(218, 28);
            lblNomBase.TabIndex = 1;
            lblNomBase.Text = "PostgreSQL - Entreprise";
            // 
            // lblTables
            // 
            lblTables.AutoSize = true;
            lblTables.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 186);
            lblTables.ForeColor = Color.Green;
            lblTables.Location = new Point(15, 99);
            lblTables.Name = "lblTables";
            lblTables.Size = new Size(83, 30);
            lblTables.TabIndex = 2;
            lblTables.Text = "TABLES";
            // 
            // btnDepartements
            // 
            btnDepartements.BackColor = Color.PaleGreen;
            btnDepartements.FlatStyle = FlatStyle.Flat;
            btnDepartements.ForeColor = Color.Green;
            btnDepartements.Location = new Point(27, 159);
            btnDepartements.Name = "btnDepartements";
            btnDepartements.Size = new Size(176, 43);
            btnDepartements.TabIndex = 3;
            btnDepartements.Text = "Départements";
            btnDepartements.UseVisualStyleBackColor = false;
            // 
            // btnEmployes
            // 
            btnEmployes.BackColor = Color.PaleGreen;
            btnEmployes.FlatStyle = FlatStyle.Flat;
            btnEmployes.ForeColor = Color.Green;
            btnEmployes.Location = new Point(27, 224);
            btnEmployes.Name = "btnEmployes";
            btnEmployes.Size = new Size(176, 43);
            btnEmployes.TabIndex = 4;
            btnEmployes.Text = "Employés";
            btnEmployes.UseVisualStyleBackColor = false;
            // 
            // btnProjet
            // 
            btnProjet.BackColor = Color.PaleGreen;
            btnProjet.FlatStyle = FlatStyle.Flat;
            btnProjet.ForeColor = Color.Green;
            btnProjet.Location = new Point(27, 294);
            btnProjet.Name = "btnProjet";
            btnProjet.Size = new Size(176, 43);
            btnProjet.TabIndex = 5;
            btnProjet.Text = "Projets";
            btnProjet.UseVisualStyleBackColor = false;
            // 
            // btnRole
            // 
            btnRole.BackColor = Color.PaleGreen;
            btnRole.FlatStyle = FlatStyle.Flat;
            btnRole.ForeColor = Color.Green;
            btnRole.Location = new Point(27, 368);
            btnRole.Name = "btnRole";
            btnRole.Size = new Size(176, 43);
            btnRole.TabIndex = 6;
            btnRole.Text = "Roles";
            btnRole.UseVisualStyleBackColor = false;
            // 
            // btnEmployesProjets
            // 
            btnEmployesProjets.BackColor = Color.PaleGreen;
            btnEmployesProjets.FlatStyle = FlatStyle.Flat;
            btnEmployesProjets.ForeColor = Color.Green;
            btnEmployesProjets.Location = new Point(27, 437);
            btnEmployesProjets.Name = "btnEmployesProjets";
            btnEmployesProjets.Size = new Size(176, 43);
            btnEmployesProjets.TabIndex = 7;
            btnEmployesProjets.Text = "Employes-Projets";
            btnEmployesProjets.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(1178, 694);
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
    }
}
