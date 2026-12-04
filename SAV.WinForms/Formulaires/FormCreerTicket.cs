using SAV.Metier.Modeles;
using SAV.Metier.Services;
using SAV.WinForms.Outils;

namespace SAV.WinForms.Formulaires
{
    /// <summary>
    /// Formulaire de création d'un ticket SAV sur un article (F04).
    /// Les règles (RG06, RG07...) sont vérifiées par TicketService, pas par la fenêtre :
    /// la fenêtre ne fait qu'aider l'utilisateur à bien remplir.
    /// </summary>
    public partial class FormCreerTicket : Form
    {
        private readonly OrderLine ligne;

        public FormCreerTicket(OrderLine ligne, string numeroCommande)
        {
            InitializeComponent();
            this.ligne = ligne;

            lblArticle.Text = "Article : " + ligne.Produit.Nom + " (réf. " + ligne.Produit.Reference + ")"
                + "   —   Commande " + numeroCommande;
            lblQuantiteAchetee.Text = "Quantité achetée : " + ligne.Quantite;
        }

        private void FormCreerTicket_Load(object sender, EventArgs e)
        {
            // RG06 : la quantité ne peut pas dépasser la quantité achetée.
            numQuantite.Minimum = 1;
            numQuantite.Maximum = ligne.Quantite;
            numQuantite.Value = 1;

            // Remplissage des listes déroulantes à partir des énumérations.
            foreach (MotifRetour motif in Enum.GetValues<MotifRetour>())
            {
                cboMotif.Items.Add(new Choix<MotifRetour>(motif, Libelles.Motif(motif)));
            }
            foreach (EtatArticle etat in Enum.GetValues<EtatArticle>())
            {
                cboEtat.Items.Add(new Choix<EtatArticle>(etat, Libelles.Etat(etat)));
            }
            foreach (SolutionSouhaitee solution in Enum.GetValues<SolutionSouhaitee>())
            {
                cboSolution.Items.Add(new Choix<SolutionSouhaitee>(solution, Libelles.Solution(solution)));
            }

            txtDescription.MaxLength = TicketService.LongueurMaxDescription;
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            // RG08 : le client doit faire un choix dans chaque liste.
            if (cboMotif.SelectedItem == null || cboEtat.SelectedItem == null || cboSolution.SelectedItem == null)
            {
                Affichage.Avertir("Veuillez choisir un motif, l'état de l'article et la solution souhaitée.");
                return;
            }

            MotifRetour motif = ((Choix<MotifRetour>)cboMotif.SelectedItem).Valeur;
            EtatArticle etat = ((Choix<EtatArticle>)cboEtat.SelectedItem).Valeur;
            SolutionSouhaitee solution = ((Choix<SolutionSouhaitee>)cboSolution.SelectedItem).Valeur;

            try
            {
                int numeroTicket = AppServices.Tickets.CreerTicket(Session.UtilisateurConnecte, ligne.Id,
                    (int)numQuantite.Value, motif, etat, solution, txtDescription.Text);

                Affichage.Informer("Votre ticket n°" + numeroTicket + " a été créé avec le statut « Nouveau ».\n"
                    + "Vous pouvez suivre son traitement dans « Mes tickets SAV ».");

                // DialogResult = OK ferme la fenêtre et indique que la création a réussi.
                DialogResult = DialogResult.OK;
            }
            catch (RegleMetierException ex)
            {
                // Une règle n'est pas respectée : on affiche pourquoi et on laisse corriger.
                Affichage.Avertir(ex.Message);
            }
        }
    }
}
