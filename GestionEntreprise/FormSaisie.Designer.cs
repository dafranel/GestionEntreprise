namespace GestionEntreprise
{
    partial class FormSaisie
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitre = new Label();
            tlpChamps = new TableLayoutPanel();
            flpBoutons = new FlowLayoutPanel();
            btnAnnuler = new Button();
            btnValider = new Button();
            flpBoutons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.Dock = DockStyle.Top;
            lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitre.Location = new Point(0, 0);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(778, 41);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Saisie des informations";
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpChamps
            // 
            tlpChamps.AutoScroll = true;
            tlpChamps.BackColor = SystemColors.Control;
            tlpChamps.BackgroundImageLayout = ImageLayout.None;
            tlpChamps.ColumnCount = 2;
            tlpChamps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpChamps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpChamps.Dock = DockStyle.Fill;
            tlpChamps.Location = new Point(0, 0);
            tlpChamps.Name = "tlpChamps";
            tlpChamps.Padding = new Padding(15);
            tlpChamps.RowCount = 1;
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChamps.Size = new Size(778, 474);
            tlpChamps.TabIndex = 1;
            // 
            // flpBoutons
            // 
            flpBoutons.Controls.Add(btnAnnuler);
            flpBoutons.Controls.Add(btnValider);
            flpBoutons.Dock = DockStyle.Bottom;
            flpBoutons.FlowDirection = FlowDirection.RightToLeft;
            flpBoutons.Location = new Point(0, 474);
            flpBoutons.Name = "flpBoutons";
            flpBoutons.Padding = new Padding(10);
            flpBoutons.Size = new Size(778, 70);
            flpBoutons.TabIndex = 2;
            flpBoutons.WrapContents = false;
            // 
            // btnAnnuler
            // 
            btnAnnuler.DialogResult = DialogResult.Cancel;
            btnAnnuler.ForeColor = Color.Black;
            btnAnnuler.Location = new Point(643, 13);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(112, 34);
            btnAnnuler.TabIndex = 0;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            // 
            // btnValider
            // 
            btnValider.DialogResult = DialogResult.Cancel;
            btnValider.Location = new Point(525, 13);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(112, 34);
            btnValider.TabIndex = 1;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // FormSaisie
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 544);
            Controls.Add(lblTitre);
            Controls.Add(tlpChamps);
            Controls.Add(flpBoutons);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSaisie";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = " Saisie des informations";
            flpBoutons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitre;
        private TableLayoutPanel tlpChamps;
        private FlowLayoutPanel flpBoutons;
        private Button btnAnnuler;
        private Button btnValider;
    }
}