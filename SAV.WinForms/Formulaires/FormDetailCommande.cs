using SAV.Metier.Modeles;
using SAV.WinForms.Outils;

namespace SAV.WinForms.Formulaires
{
    /// <summary>
    /// Détail d'une commande : ses articles (F03).
    /// Depuis ici, le client choisit l'article sur lequel il ouvre un ticket (F04).
    /// </summary>
    public partial class FormDetailCommande : Form
    {
        private readonly int idCommande;
        private Order commande;
        private List<OrderLine> lignes;

        public FormDetailCommande(int idCommande)
        {
            InitializeComponent();
            this.idCommande = idCommande;
        }

        private void FormDetailCommande_Load(object sender, EventArgs e)
        {
            // Le service vérifie que la commande appartient bien au client (RG02).
            commande = AppServices.Commandes.ConsulterCommande(Session.UtilisateurConnecte, idCommande);
            lignes = AppServices.Commandes.ConsulterLignes(Session.UtilisateurConnecte, idCommande);

            lblTitre.Text = "Commande " + commande.Numero;
            lblInfos.Text = "Passée le " + Affichage.Date(commande.DateCommande) + "  —  Statut : " + commande.Statut;

            decimal totalCommande = 0;
            grilleLignes.Rows.Clear();
            foreach (OrderLine ligne in lignes)
            {
                grilleLignes.Rows.Add(ligne.Id, ligne.Produit.Reference, ligne.Produit.Nom, ligne.Quantite,
                    Affichage.Prix(ligne.PrixUnitaire), Affichage.Prix(ligne.Total));
                totalCommande += ligne.Total;
            }
            lblTotal.Text = "Total de la commande : " + Affichage.Prix(totalCommande);
        }

        private void btnCreerTicket_Click(object sender, EventArgs e)
        {
            int idLigne = Affichage.IdSelectionne(grilleLignes, colId);
            if (idLigne == -1)
            {
                Affichage.Avertir("Sélectionnez d'abord l'article concerné dans la liste.");
                return;
            }

            OrderLine ligne = lignes.Find(l => l.Id == idLigne);
            using (FormCreerTicket fenetre = new FormCreerTicket(ligne, commande.Numero))
            {
                fenetre.ShowDialog(this);
            }
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
