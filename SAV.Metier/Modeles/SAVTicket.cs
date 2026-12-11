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

        /// <summary>
        /// Agent SAV à qui le ticket est assigné (RG14).
        /// "int?" signifie que la valeur peut être vide (null) : ticket pas encore assigné.
        /// </summary>
        public int? IdAgent { get; set; }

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

        /// <summary>Prénom et nom de l'agent assigné, ou null si le ticket n'est pas assigné.</summary>
        public string NomAgent { get; set; }

        /// <summary>Spécialité de l'agent assigné (ex. "Livraison et colis"), ou null.</summary>
        public string SpecialiteAgent { get; set; }

        public bool EstAssigne
        {
            get { return IdAgent != null; }
        }
    }
}
