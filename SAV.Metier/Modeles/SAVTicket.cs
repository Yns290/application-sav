namespace SAV.Metier.Modeles
{
    /// <summary>
    /// Ticket SAV (table "ticket_sav"). Classe SAVTicket du diagramme.
    /// Un ticket concerne exactement une ligne de commande (RG05).
    /// </summary>
    public class SAVTicket
    {
        // ---- Colonnes de la table ticket_sav ----
        public int Id { get; set; }
        public int IdLigneCommande { get; set; }

        /// <summary>Quantité concernée : entre 1 et la quantité achetée (RG06).</summary>
        public int Quantite { get; set; }

        public MotifRetour Motif { get; set; }
        public EtatArticle EtatArticle { get; set; }
        public string Description { get; set; }
        public SolutionSouhaitee ResolutionSouhaitee { get; set; }
        public StatutTicket Statut { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime DateModification { get; set; }

        // ---- Informations d'affichage, remplies par jointure avec les autres tables ----
        public string NomProduit { get; set; }
        public string ReferenceProduit { get; set; }
        public string NumeroCommande { get; set; }
        public int QuantiteAchetee { get; set; }
        public int IdClient { get; set; }
        public string NomClient { get; set; }
    }
}
