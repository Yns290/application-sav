namespace SAV.WinForms.Formulaires
{
    partial class FormTicketsSav
    {
        /// <summary>Variable nécessaire au concepteur.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Nettoyage des ressources utilisées.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            lblBonjour = new Label();
            lblFiltre = new Label();
            cboFiltre = new ComboBox();
            lblCompteur = new Label();
            btnActualiser = new Button();
            grilleTickets = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colClient = new DataGridViewTextBoxColumn();
            colCommande = new DataGridViewTextBoxColumn();
            colProduit = new DataGridViewTextBoxColumn();
            colQuantite = new DataGridViewTextBoxColumn();
            colMotif = new DataGridViewTextBoxColumn();
            colSolution = new DataGridViewTextBoxColumn();
            colAgent = new DataGridViewTextBoxColumn();
            colStatut = new DataGridViewTextBoxColumn();
            btnTraiter = new Button();
            btnDeconnexion = new Button();
            ((System.ComponentModel.ISupportInitialize)grilleTickets).BeginInit();
            SuspendLayout();
            //
            // lblBonjour
            //
            lblBonjour.AutoSize = true;
            lblBonjour.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBonjour.Location = new Point(20, 18);
            lblBonjour.Name = "lblBonjour";
            lblBonjour.Text = "Bonjour";
            //
            // lblFiltre
            //
            lblFiltre.AutoSize = true;
            lblFiltre.Location = new Point(22, 63);
            lblFiltre.Name = "lblFiltre";
            lblFiltre.Text = "Afficher :";
            //
            // cboFiltre
            //
            cboFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltre.Location = new Point(85, 60);
            cboFiltre.Name = "cboFiltre";
            cboFiltre.Size = new Size(230, 23);
            cboFiltre.TabIndex = 0;
            cboFiltre.SelectedIndexChanged += cboFiltre_SelectedIndexChanged;
            //
            // lblCompteur
            //
            lblCompteur.AutoSize = true;
            lblCompteur.ForeColor = Color.DimGray;
            lblCompteur.Location = new Point(330, 63);
            lblCompteur.Name = "lblCompteur";
            lblCompteur.Text = "";
            //
            // btnActualiser
            //
            btnActualiser.Location = new Point(920, 55);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(120, 32);
            btnActualiser.TabIndex = 1;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            //
            // grilleTickets
            //
            grilleTickets.AllowUserToAddRows = false;
            grilleTickets.AllowUserToDeleteRows = false;
            grilleTickets.AllowUserToResizeRows = false;
            grilleTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleTickets.BackgroundColor = Color.White;
            grilleTickets.Columns.AddRange(new DataGridViewColumn[] { colId, colDate, colClient, colCommande, colProduit, colQuantite, colMotif, colSolution, colAgent, colStatut });
            grilleTickets.Location = new Point(20, 100);
            grilleTickets.MultiSelect = false;
            grilleTickets.Name = "grilleTickets";
            grilleTickets.ReadOnly = true;
            grilleTickets.RowHeadersVisible = false;
            grilleTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilleTickets.Size = new Size(1020, 320);
            grilleTickets.TabIndex = 2;
            grilleTickets.CellDoubleClick += grilleTickets_CellDoubleClick;
            //
            // colId
            //
            colId.FillWeight = 35F;
            colId.HeaderText = "N°";
            colId.Name = "colId";
            //
            // colDate
            //
            colDate.FillWeight = 65F;
            colDate.HeaderText = "Créé le";
            colDate.Name = "colDate";
            //
            // colClient
            //
            colClient.FillWeight = 85F;
            colClient.HeaderText = "Client";
            colClient.Name = "colClient";
            //
            // colCommande
            //
            colCommande.FillWeight = 85F;
            colCommande.HeaderText = "Commande";
            colCommande.Name = "colCommande";
            //
            // colProduit
            //
            colProduit.FillWeight = 110F;
            colProduit.HeaderText = "Article";
            colProduit.Name = "colProduit";
            //
            // colQuantite
            //
            colQuantite.FillWeight = 35F;
            colQuantite.HeaderText = "Qté";
            colQuantite.Name = "colQuantite";
            //
            // colMotif
            //
            colMotif.FillWeight = 80F;
            colMotif.HeaderText = "Motif";
            colMotif.Name = "colMotif";
            //
            // colSolution
            //
            colSolution.FillWeight = 75F;
            colSolution.HeaderText = "Solution";
            colSolution.Name = "colSolution";
            //
            // colAgent
            //
            colAgent.FillWeight = 85F;
            colAgent.HeaderText = "Agent";
            colAgent.Name = "colAgent";
            //
            // colStatut
            //
            colStatut.FillWeight = 60F;
            colStatut.HeaderText = "Statut";
            colStatut.Name = "colStatut";
            //
            // btnTraiter
            //
            btnTraiter.Location = new Point(20, 435);
            btnTraiter.Name = "btnTraiter";
            btnTraiter.Size = new Size(200, 40);
            btnTraiter.TabIndex = 3;
            btnTraiter.Text = "Traiter le ticket";
            btnTraiter.UseVisualStyleBackColor = true;
            btnTraiter.Click += btnTraiter_Click;
            //
            // btnDeconnexion
            //
            btnDeconnexion.Location = new Point(860, 435);
            btnDeconnexion.Name = "btnDeconnexion";
            btnDeconnexion.Size = new Size(180, 40);
            btnDeconnexion.TabIndex = 4;
            btnDeconnexion.Text = "Se déconnecter";
            btnDeconnexion.UseVisualStyleBackColor = true;
            btnDeconnexion.Click += btnDeconnexion_Click;
            //
            // FormTicketsSav
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 495);
            Controls.Add(lblBonjour);
            Controls.Add(lblFiltre);
            Controls.Add(cboFiltre);
            Controls.Add(lblCompteur);
            Controls.Add(btnActualiser);
            Controls.Add(grilleTickets);
            Controls.Add(btnTraiter);
            Controls.Add(btnDeconnexion);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormTicketsSav";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Application SAV - Tickets à traiter";
            Load += FormTicketsSav_Load;
            ((System.ComponentModel.ISupportInitialize)grilleTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBonjour;
        private Label lblFiltre;
        private ComboBox cboFiltre;
        private Label lblCompteur;
        private Button btnActualiser;
        private DataGridView grilleTickets;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colClient;
        private DataGridViewTextBoxColumn colCommande;
        private DataGridViewTextBoxColumn colProduit;
        private DataGridViewTextBoxColumn colQuantite;
        private DataGridViewTextBoxColumn colMotif;
        private DataGridViewTextBoxColumn colSolution;
        private DataGridViewTextBoxColumn colAgent;
        private DataGridViewTextBoxColumn colStatut;
        private Button btnTraiter;
        private Button btnDeconnexion;
    }
}
