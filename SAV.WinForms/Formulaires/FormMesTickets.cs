using SAV.Metier.Modeles;
using SAV.WinForms.Outils;

namespace SAV.WinForms.Formulaires
{
    /// <summary>
    /// Liste des tickets du client connecté (F05).
    /// Suit le diagramme de séquence "Consulter ses tickets SAV".
    /// </summary>
    public partial class FormMesTickets : Form
    {
        public FormMesTickets()
        {
            InitializeComponent();
        }

        private void FormMesTickets_Load(object sender, EventArgs e)
        {
            ChargerTickets();
        }

        private void ChargerTickets()
        {
            grilleTickets.Rows.Clear();

            List<SAVTicket> tickets = AppServices.Tickets.ConsulterTicketsClient(Session.UtilisateurConnecte);
            foreach (SAVTicket ticket in tickets)
            {
                int index = grilleTickets.Rows.Add(ticket.Id, Affichage.Date(ticket.DateCreation), ticket.NumeroCommande,
                    ticket.NomProduit, ticket.Quantite, Libelles.Solution(ticket.ResolutionSouhaitee),
                    Affichage.AgentCourt(ticket), Libelles.Statut(ticket.Statut));
                grilleTickets.Rows[index].Cells[colStatut.Index].Style.ForeColor = Affichage.CouleurStatut(ticket.Statut);
                if (!ticket.EstAssigne)
                {
                    grilleTickets.Rows[index].Cells[colAgent.Index].Style.ForeColor = Color.DimGray;
                }
            }

            if (tickets.Count == 0)
            {
                lblInfo.Text = "Vous n'avez encore aucun ticket. Pour en créer un, ouvrez une commande depuis l'accueil.";
            }
        }

        private void OuvrirTicketSelectionne()
        {
            int idTicket = Affichage.IdSelectionne(grilleTickets, colId);
            if (idTicket == -1)
            {
                Affichage.Avertir("Sélectionnez d'abord un ticket dans la liste.");
                return;
            }

            using (FormDetailTicket fenetre = new FormDetailTicket(idTicket))
            {
                fenetre.ShowDialog(this);
            }
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            OuvrirTicketSelectionne();
        }

        private void grilleTickets_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OuvrirTicketSelectionne();
            }
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
