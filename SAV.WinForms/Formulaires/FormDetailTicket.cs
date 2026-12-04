using SAV.Metier.Modeles;
using SAV.Metier.Services;
using SAV.WinForms.Outils;

namespace SAV.WinForms.Formulaires
{
    /// <summary>
    /// Détail d'un ticket, commun aux deux rôles :
    ///  - client : consultation seule (F06) ;
    ///  - employé SAV : consultation (F10) + accepter / refuser (F12) + faire évoluer le statut (F13).
    /// Suit le diagramme de séquence "Modifier le statut d'un ticket SAV".
    /// </summary>
    public partial class FormDetailTicket : Form
    {
        private readonly int idTicket;
        private SAVTicket ticket;

        public FormDetailTicket(int idTicket)
        {
            InitializeComponent();
            this.idTicket = idTicket;
        }

        private void FormDetailTicket_Load(object sender, EventArgs e)
        {
            bool estEmploye = Session.UtilisateurConnecte.Role == Role.EmployeSav;

            // Le client ne voit pas la zone "Traitement SAV" : on la cache et on remonte le bouton Fermer.
            if (!estEmploye)
            {
                grpTraitement.Visible = false;
                btnFermer.Top = grpTraitement.Top;
                ClientSize = new Size(ClientSize.Width, btnFermer.Bottom + 15);
            }

            AfficherTicket();
        }

        /// <summary>(Re)lit le ticket en base et met à jour l'affichage.</summary>
        private void AfficherTicket()
        {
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

            if (grpTraitement.Visible)
            {
                PreparerTraitement();
            }
        }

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
