using SAV.Metier.Modeles;
using SAV.Metier.Services;
using SAV.WinForms.Outils;

namespace SAV.WinForms.Formulaires
{
    /// <summary>
    /// Détail d'un ticket, commun aux trois rôles. La zone du bas change selon le rôle :
    ///  - client         : consultation seule (F06), il voit quel agent s'occupe de son ticket ;
    ///  - administrateur : zone "Affectation" pour assigner / réassigner le ticket à un agent (RG13, RG14) ;
    ///  - agent assigné  : zone "Traitement SAV" pour accepter / refuser (F12) et faire évoluer le statut (F13).
    /// Suit le diagramme de séquence "Modifier le statut d'un ticket SAV".
    /// </summary>
    public partial class FormDetailTicket : Form
    {
        private readonly int idTicket;
        private SAVTicket ticket;
        private bool estAdministrateur;
        private bool estAgent;

        public FormDetailTicket(int idTicket)
        {
            InitializeComponent();
            this.idTicket = idTicket;
        }

        private void FormDetailTicket_Load(object sender, EventArgs e)
        {
            estAdministrateur = Session.UtilisateurConnecte.Role == Role.Administrateur;
            estAgent = Session.UtilisateurConnecte.Role == Role.AgentSav;

            // On n'affiche que la zone d'action du rôle connecté, placée sous la description,
            // puis on remonte le bouton Fermer et on ajuste la hauteur de la fenêtre.
            int emplacementZone = grpTraitement.Top;
            grpAffectation.Visible = estAdministrateur;
            grpTraitement.Visible = estAgent;

            if (estAdministrateur)
            {
                grpAffectation.Top = emplacementZone;
                btnFermer.Top = grpAffectation.Bottom + 13;
            }
            else if (estAgent)
            {
                btnFermer.Top = grpTraitement.Bottom + 13;
            }
            else
            {
                btnFermer.Top = emplacementZone;   // client : aucune zone d'action
            }
            ClientSize = new Size(ClientSize.Width, btnFermer.Bottom + 15);

            AfficherTicket();
        }

        /// <summary>(Re)lit le ticket en base et met à jour l'affichage.</summary>
        private void AfficherTicket()
        {
            // Le service vérifie que l'utilisateur a le droit de voir ce ticket.
            ticket = AppServices.Tickets.ConsulterTicket(Session.UtilisateurConnecte, idTicket);

            Text = "Application SAV - Ticket n°" + ticket.Id;
            lblTitre.Text = "Ticket n°" + ticket.Id;
            lblStatut.Text = "Statut : " + Libelles.Statut(ticket.Statut);
            lblStatut.ForeColor = Affichage.CouleurStatut(ticket.Statut);

            lblClient.Text = ticket.NomClient;
            lblCommande.Text = ticket.NumeroCommande;
            lblArticle.Text = ticket.NomProduit + " (réf. " + ticket.ReferenceProduit + ")";
            lblQuantite.Text = ticket.Quantite + " sur " + ticket.QuantiteAchetee + " acheté(s)";
            lblMotif.Text = Libelles.Motif(ticket.Motif);
            lblEtat.Text = Libelles.Etat(ticket.EtatArticle);
            lblSolution.Text = Libelles.Solution(ticket.ResolutionSouhaitee);
            lblDateCreation.Text = Affichage.DateHeure(ticket.DateCreation);
            lblDateModification.Text = Affichage.DateHeure(ticket.DateModification);
            txtDescription.Text = ticket.Description;

            if (ticket.EstAssigne)
            {
                lblAgent.Text = ticket.NomAgent;
                lblAgent.ForeColor = SystemColors.ControlText;
            }
            else
            {
                lblAgent.Text = "Pas encore assigné";
                lblAgent.ForeColor = Color.Firebrick;
            }

            if (estAdministrateur)
            {
                PreparerAffectation();
            }
            if (estAgent)
            {
                PreparerTraitement();
            }
        }

        // =====================================================================
        //  Zone "Affectation" (administrateur)
        // =====================================================================

        /// <summary>Remplit la liste des agents, avec leur spécialité pour aider à choisir.</summary>
        private void PreparerAffectation()
        {
            cboAgent.Items.Clear();
            List<User> agents = AppServices.Tickets.ListerAgents(Session.UtilisateurConnecte);
            foreach (User agent in agents)
            {
                cboAgent.Items.Add(new Choix<int>(agent.Id, agent.NomComplet + "  –  " + agent.Specialite));

                // On présélectionne l'agent actuel du ticket (s'il y en a un).
                if (agent.Id == ticket.IdAgent)
                {
                    cboAgent.SelectedIndex = cboAgent.Items.Count - 1;
                }
            }

            bool estFerme = ticket.Statut == StatutTicket.Ferme;
            cboAgent.Enabled = !estFerme;
            btnAssigner.Enabled = !estFerme;
            btnAssigner.Text = ticket.EstAssigne ? "Réassigner" : "Assigner";

            if (estFerme)
            {
                lblAffectationAide.Text = "Ce ticket est fermé : il ne peut plus être réassigné.";
            }
            else if (ticket.EstAssigne)
            {
                lblAffectationAide.Text = "Ticket assigné à " + ticket.NomAgent + ". Vous pouvez le confier à un autre agent.";
            }
            else
            {
                lblAffectationAide.Text = "Choisissez l'agent dont la spécialité correspond au problème.";
            }
        }

        private void btnAssigner_Click(object sender, EventArgs e)
        {
            if (cboAgent.SelectedItem == null)
            {
                Affichage.Avertir("Choisissez d'abord un agent dans la liste.");
                return;
            }

            int idAgent = ((Choix<int>)cboAgent.SelectedItem).Valeur;
            try
            {
                AppServices.Tickets.AssignerTicket(Session.UtilisateurConnecte, idTicket, idAgent);
                AfficherTicket();
            }
            catch (RegleMetierException ex)
            {
                Affichage.Avertir(ex.Message);
            }
        }

        // =====================================================================
        //  Zone "Traitement SAV" (agent assigné)
        // =====================================================================

        /// <summary>Active seulement les actions autorisées par le cycle de vie du ticket.</summary>
        private void PreparerTraitement()
        {
            StatutTicket[] suivants = CycleTicket.StatutsSuivants(ticket.Statut);

            // F12 : Accepter / Refuser (possible uniquement quand le ticket est "En cours").
            btnAccepter.Enabled = suivants.Contains(StatutTicket.Accepte);
            btnRefuser.Enabled = suivants.Contains(StatutTicket.Refuse);

            // F13 : les autres évolutions (Nouveau -> En cours, Accepté -> Résolu, ... -> Fermé).
            cboStatut.Items.Clear();
            foreach (StatutTicket statut in suivants)
            {
                if (statut != StatutTicket.Accepte && statut != StatutTicket.Refuse)
                {
                    cboStatut.Items.Add(new Choix<StatutTicket>(statut, Libelles.Statut(statut)));
                }
            }

            bool evolutionPossible = cboStatut.Items.Count > 0;
            cboStatut.Enabled = evolutionPossible;
            btnAppliquer.Enabled = evolutionPossible;
            if (evolutionPossible)
            {
                cboStatut.SelectedIndex = 0;
            }

            if (suivants.Length == 0)
            {
                lblAide.Text = "Ce ticket est fermé : son traitement est terminé.";
            }
            else if (btnAccepter.Enabled)
            {
                lblAide.Text = "Analysez la demande puis acceptez-la ou refusez-la.";
            }
            else
            {
                lblAide.Text = "Choisissez le statut suivant puis cliquez sur « Appliquer ».";
            }
        }

        private void ChangerStatut(StatutTicket nouveauStatut)
        {
            try
            {
                AppServices.Tickets.ChangerStatut(Session.UtilisateurConnecte, idTicket, nouveauStatut);
                AfficherTicket();
            }
            catch (RegleMetierException ex)
            {
                Affichage.Avertir(ex.Message);
            }
        }

        private void btnAccepter_Click(object sender, EventArgs e)
        {
            DialogResult reponse = MessageBox.Show("Accepter la demande du ticket n°" + ticket.Id + " ?",
                "Application SAV", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (reponse == DialogResult.Yes)
            {
                ChangerStatut(StatutTicket.Accepte);
            }
        }

        private void btnRefuser_Click(object sender, EventArgs e)
        {
            DialogResult reponse = MessageBox.Show("Refuser la demande du ticket n°" + ticket.Id + " ?",
                "Application SAV", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (reponse == DialogResult.Yes)
            {
                ChangerStatut(StatutTicket.Refuse);
            }
        }

        private void btnAppliquer_Click(object sender, EventArgs e)
        {
            if (cboStatut.SelectedItem == null)
            {
                return;
            }
            StatutTicket nouveauStatut = ((Choix<StatutTicket>)cboStatut.SelectedItem).Valeur;
            ChangerStatut(nouveauStatut);
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
