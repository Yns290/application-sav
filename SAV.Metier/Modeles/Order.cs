namespace SAV.Metier.Modeles
{
    /// <summary>Commande d'un client (table "commande"). Classe Order du diagramme.</summary>
    public class Order
    {
        public int Id { get; set; }

        /// <summary>Client propriétaire de la commande (RG03).</summary>
        public int IdUtilisateur { get; set; }

        public string Numero { get; set; }
        public DateTime DateCommande { get; set; }
        public string Statut { get; set; }
    }
}
