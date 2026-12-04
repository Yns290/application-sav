namespace SAV.Metier.Modeles
{
    /// <summary>
    /// Ligne de commande : un produit acheté dans une commande (table "ligne_commande").
    /// Classe OrderLine du diagramme. C'est sur une ligne que le client ouvre un ticket.
    /// </summary>
    public class OrderLine
    {
        public int Id { get; set; }
        public int IdCommande { get; set; }
        public int IdProduit { get; set; }

        /// <summary>Quantité achetée (sert de limite pour RG06).</summary>
        public int Quantite { get; set; }

        public decimal PrixUnitaire { get; set; }

        /// <summary>Le produit acheté (rempli par jointure SQL).</summary>
        public Product Produit { get; set; }

        public decimal Total
        {
            get { return Quantite * PrixUnitaire; }
        }
    }
}
