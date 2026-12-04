namespace SAV.WinForms.Formulaires
{
    partial class FormCommandes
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
            lblInfo = new Label();
            grilleCommandes = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colNumero = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colStatut = new DataGridViewTextBoxColumn();
            btnVoirCommande = new Button();
            btnMesTickets = new Button();
            btnDeconnexion = new Button();
            ((System.ComponentModel.ISupportInitialize)grilleCommandes).BeginInit();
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
            // lblInfo
            //
            lblInfo.AutoSize = true;
            lblInfo.ForeColor = Color.DimGray;
            lblInfo.Location = new Point(22, 55);
            lblInfo.Name = "lblInfo";
            lblInfo.Text = "Voici vos commandes. Sélectionnez-en une puis cliquez sur « Voir la commande ».";
            //
            // grilleCommandes
            //
            grilleCommandes.AllowUserToAddRows = false;
            grilleCommandes.AllowUserToDeleteRows = false;
            grilleCommandes.AllowUserToResizeRows = false;
            grilleCommandes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleCommandes.BackgroundColor = Color.White;
            grilleCommandes.Columns.AddRange(new DataGridViewColumn[] { colId, colNumero, colDate, colStatut });
            grilleCommandes.Location = new Point(20, 85);
            grilleCommandes.MultiSelect = false;
            grilleCommandes.Name = "grilleCommandes";
            grilleCommandes.ReadOnly = true;
            grilleCommandes.RowHeadersVisible = false;
            grilleCommandes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilleCommandes.Size = new Size(720, 300);
            grilleCommandes.TabIndex = 0;
            grilleCommandes.CellDoubleClick += grilleCommandes_CellDoubleClick;
            //
            // colId
            //
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.Visible = false;
            //
            // colNumero
            //
            colNumero.HeaderText = "N° de commande";
            colNumero.Name = "colNumero";
            //
            // colDate
            //
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            //
            // colStatut
            //
            colStatut.HeaderText = "Statut";
            colStatut.Name = "colStatut";
            //
            // btnVoirCommande
            //
            btnVoirCommande.Location = new Point(20, 400);
            btnVoirCommande.Name = "btnVoirCommande";
            btnVoirCommande.Size = new Size(180, 40);
            btnVoirCommande.TabIndex = 1;
            btnVoirCommande.Text = "Voir la commande";
            btnVoirCommande.UseVisualStyleBackColor = true;
            btnVoirCommande.Click += btnVoirCommande_Click;
            //
            // btnMesTickets
            //
            btnMesTickets.Location = new Point(210, 400);
            btnMesTickets.Name = "btnMesTickets";
            btnMesTickets.Size = new Size(180, 40);
            btnMesTickets.TabIndex = 2;
            btnMesTickets.Text = "Mes tickets SAV";
            btnMesTickets.UseVisualStyleBackColor = true;
            btnMesTickets.Click += btnMesTickets_Click;
            //
            // btnDeconnexion
            //
            btnDeconnexion.Location = new Point(560, 400);
            btnDeconnexion.Name = "btnDeconnexion";
            btnDeconnexion.Size = new Size(180, 40);
            btnDeconnexion.TabIndex = 3;
            btnDeconnexion.Text = "Se déconnecter";
            btnDeconnexion.UseVisualStyleBackColor = true;
            btnDeconnexion.Click += btnDeconnexion_Click;
            //
            // FormCommandes
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 460);
            Controls.Add(lblBonjour);
            Controls.Add(lblInfo);
            Controls.Add(grilleCommandes);
            Controls.Add(btnVoirCommande);
            Controls.Add(btnMesTickets);
            Controls.Add(btnDeconnexion);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormCommandes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Application SAV - Mes commandes";
            Load += FormCommandes_Load;
            ((System.ComponentModel.ISupportInitialize)grilleCommandes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBonjour;
        private Label lblInfo;
        private DataGridView grilleCommandes;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colNumero;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colStatut;
        private Button btnVoirCommande;
        private Button btnMesTickets;
        private Button btnDeconnexion;
    }
}
