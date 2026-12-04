using SAV.Metier.Modeles;
using SAV.WinForms.Outils;

namespace SAV.WinForms.Formulaires
{
    /// <summary>
    /// Accueil de l'employé SAV : tous les tickets, avec un filtre (F09).
    /// </summary>
    public partial class FormTicketsSav : Form
    {
        private const int FiltreATraiter = 0;  // tous sauf "Fermé"
        private const int FiltreTous = 1;

        public FormTicketsSav()
        {
            InitializeComponent();
        }

        private void FormTicketsSav_Load(object sender, EventArgs e)
        {
            lblBonjour.Text = "Bonjour " + Session.UtilisateurConnecte.Prenom + "  —  Espace employé SAV";

            // Liste du filtre : 2 choix généraux puis un choix par statut.
            cboFiltre.Items.Add("À traiter (non fermés)");
            cboFiltre.Items.Add("Tous les tickets");
            foreach (StatutTicket statut in Enum.GetValues<StatutTicket>())
            {
                cboFiltre.Items.Add(new Choix<StatutTicket>(statut, "Statut : " + Libelles.Statut(statut)));
            }

            // Changer SelectedIndex déclenche cboFiltre_SelectedIndexChanged, qui charge la liste.
            cboFiltre.SelectedIndex = FiltreATraiter;
        }

        private void ChargerTickets()
        {
            grilleTickets.Rows.Clear();

            List<SAVTicket> tickets = AppServices.Tickets.ConsulterTousLesTickets(Session.UtilisateurConnecte);
            int nombreAffiches = 0;
            foreach (SAVTicket ticket in tickets)
            {
                if (!CorrespondAuFiltre(ticket))
                {
                    continue;
                }

                int index = grilleTickets.Rows.Add(ticket.Id, Affichage.Date(ticket.DateCreation), ticket.NomClient,
                    ticket.NumeroCommande, ticket.NomProduit, ticket.Quantite, Libelles.Motif(ticket.Motif),
                    Libelles.Solution(ticket.ResolutionSouhaitee), Libelles.Statut(ticket.Statut));
                grilleTickets.Rows[index].Cells[colStatut.Index].Style.ForeColor = Affichage.CouleurStatut(ticket.Statut);
                nombreAffiches++;
            }

            lblCompteur.Text = nombreAffiches + " ticket(s) affiché(s) sur " + tickets.Count;
        }

        private bool CorrespondAuFiltre(SAVTicket ticket)
        {
            if (cboFiltre.SelectedItem is Choix<StatutTicket> choix)
            {
                return ticket.Statut == choix.Valeur;
            }
            if (cboFiltre.SelectedIndex == FiltreATraiter)
            {
                return ticket.Statut != StatutTicket.Ferme;
            }
            return true; // FiltreTous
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

            // Le statut a peut-être changé : on recharge la liste.
            ChargerTickets();
        }

        private void cboFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChargerTickets();
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerTickets();
        }

        private void btnTraiter_Click(object sender, EventArgs e)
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

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
