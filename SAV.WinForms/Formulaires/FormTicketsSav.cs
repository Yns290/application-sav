using SAV.Metier.Modeles;
using SAV.WinForms.Outils;

namespace SAV.WinForms.Formulaires
{
    /// <summary>
    /// Accueil du personnel SAV. Une seule fenêtre qui s'adapte au rôle :
    ///  - administrateur : TOUS les tickets (F09), avec la colonne "Agent" et le filtre "Non assignés" ;
    ///  - agent SAV      : UNIQUEMENT les tickets qui lui sont assignés (RG15).
    /// </summary>
    public partial class FormTicketsSav : Form
    {
        // Textes des filtres généraux (les autres filtres sont un par statut).
        private const string FiltreATraiter = "À traiter (non fermés)";
        private const string FiltreTous = "Tous les tickets";
        private const string FiltreNonAssignes = "Non assignés";

        private bool estAdministrateur;

        public FormTicketsSav()
        {
            InitializeComponent();
        }

        private void FormTicketsSav_Load(object sender, EventArgs e)
        {
            User utilisateur = Session.UtilisateurConnecte;
            estAdministrateur = utilisateur.Role == Role.Administrateur;

            if (estAdministrateur)
            {
                Text = "Application SAV - Administration des tickets";
                lblBonjour.Text = "Bonjour " + utilisateur.Prenom + "  —  Administration SAV";
                btnTraiter.Text = "Ouvrir / assigner";
            }
            else
            {
                Text = "Application SAV - Mes tickets à traiter";
                lblBonjour.Text = "Bonjour " + utilisateur.Prenom + "  —  Agent SAV (" + utilisateur.Specialite + ")";
                btnTraiter.Text = "Traiter le ticket";
                colAgent.Visible = false;   // l'agent ne voit que ses tickets : colonne inutile
            }

            // Liste du filtre : choix généraux, puis un choix par statut.
            cboFiltre.Items.Add(FiltreATraiter);
            cboFiltre.Items.Add(FiltreTous);
            if (estAdministrateur)
            {
                cboFiltre.Items.Add(FiltreNonAssignes);
            }
            foreach (StatutTicket statut in Enum.GetValues<StatutTicket>())
            {
                cboFiltre.Items.Add(new Choix<StatutTicket>(statut, "Statut : " + Libelles.Statut(statut)));
            }

            // Changer SelectedIndex déclenche cboFiltre_SelectedIndexChanged, qui charge la liste.
            cboFiltre.SelectedIndex = 0;
        }

        private void ChargerTickets()
        {
            grilleTickets.Rows.Clear();

            // Le service renvoie tous les tickets pour l'admin, ou seulement les siens pour un agent.
            List<SAVTicket> tickets;
            if (estAdministrateur)
            {
                tickets = AppServices.Tickets.ConsulterTousLesTickets(Session.UtilisateurConnecte);
            }
            else
            {
                tickets = AppServices.Tickets.ConsulterTicketsAgent(Session.UtilisateurConnecte);
            }

            int nombreAffiches = 0;
            foreach (SAVTicket ticket in tickets)
            {
                if (!CorrespondAuFiltre(ticket))
                {
                    continue;
                }

                string agent = ticket.EstAssigne ? ticket.NomAgent : "— non assigné —";
                int index = grilleTickets.Rows.Add(ticket.Id, Affichage.Date(ticket.DateCreation), ticket.NomClient,
                    ticket.NumeroCommande, ticket.NomProduit, ticket.Quantite, Libelles.Motif(ticket.Motif),
                    Libelles.Solution(ticket.ResolutionSouhaitee), agent, Libelles.Statut(ticket.Statut));
                grilleTickets.Rows[index].Cells[colStatut.Index].Style.ForeColor = Affichage.CouleurStatut(ticket.Statut);
                if (!ticket.EstAssigne)
                {
                    grilleTickets.Rows[index].Cells[colAgent.Index].Style.ForeColor = Color.Firebrick;
                }
                nombreAffiches++;
            }

            lblCompteur.Text = nombreAffiches + " ticket(s) affiché(s) sur " + tickets.Count;
        }

        private bool CorrespondAuFiltre(SAVTicket ticket)
        {
            // Filtre "un statut précis"
            if (cboFiltre.SelectedItem is Choix<StatutTicket> choix)
            {
                return ticket.Statut == choix.Valeur;
            }

            // Filtres généraux (l'élément choisi est alors un simple texte)
            string filtre = cboFiltre.SelectedItem as string;
            if (filtre == FiltreATraiter)
            {
                return ticket.Statut != StatutTicket.Ferme;
            }
            if (filtre == FiltreNonAssignes)
            {
                return !ticket.EstAssigne;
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

            // Le statut ou l'agent a peut-être changé : on recharge la liste.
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
