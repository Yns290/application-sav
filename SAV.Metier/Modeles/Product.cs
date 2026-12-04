namespace SAV.Metier.Modeles
{
    /// <summary>Produit vendu (table "produit"). Classe Product du diagramme.</summary>
    public class Product
    {
        public int Id { get; set; }
        public string Reference { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public decimal Prix { get; set; }
    }
}
