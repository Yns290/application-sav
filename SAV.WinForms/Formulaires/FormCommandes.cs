using SAV.Metier.Modeles;
using SAV.WinForms.Outils;

namespace SAV.WinForms.Formulaires
{
    /// <summary>
    /// Accueil du client : la liste de ses commandes (F02).
    /// Suit le diagramme de séquence "Consulter ses commandes".
    /// </summary>
    public partial class FormCommandes : Form
    {
        public FormCommandes()
        {
            InitializeComponent();
        }

        private void FormCommandes_Load(object sender, EventArgs e)
        {
            lblBonjour.Text = "Bonjour " + Session.UtilisateurConnecte.Prenom;
            ChargerCommandes();
        }

        private void ChargerCommandes()
        {
            grilleCommandes.Rows.Clear();

            List<Order> commandes = AppServices.Commandes.ConsulterCommandes(Session.UtilisateurConnecte);
            foreach (Order commande in commandes)
            {
                grilleCommandes.Rows.Add(commande.Id, commande.Numero, Affichage.Date(commande.DateCommande), commande.Statut);
            }

            if (commandes.Count == 0)
            {
                lblInfo.Text = "Vous n'avez encore passé aucune commande.";
            }
        }

        private void OuvrirCommandeSelectionnee()
        {
            int idCommande = Affichage.IdSelectionne(grilleCommandes, colId);
            if (idCommande == -1)
            {
                Affichage.Avertir("Sélectionnez d'abord une commande dans la liste.");
                return;
            }

            using (FormDetailCommande fenetre = new FormDetailCommande(idCommande))
            {
                fenetre.ShowDialog(this);
            }
        }

        private void btnVoirCommande_Click(object sender, EventArgs e)
        {
            OuvrirCommandeSelectionnee();
        }

        private void grilleCommandes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OuvrirCommandeSelectionnee();
            }
        }

        private void btnMesTickets_Click(object sender, EventArgs e)
        {
            using (FormMesTickets fenetre = new FormMesTickets())
            {
                fenetre.ShowDialog(this);
            }
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
