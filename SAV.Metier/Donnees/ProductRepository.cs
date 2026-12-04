using Microsoft.Data.Sqlite;
using SAV.Metier.Modeles;

namespace SAV.Metier.Donnees
{
    /// <summary>Accès à la table "produit".</summary>
    public class ProductRepository
    {
        private readonly BaseDeDonnees baseDeDonnees;

        public ProductRepository(BaseDeDonnees baseDeDonnees)
        {
            this.baseDeDonnees = baseDeDonnees;
        }

        /// <summary>Retourne le produit, ou null s'il n'existe pas.</summary>
        public Product Find(int id)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = "SELECT id, reference, nom, description, prix FROM produit WHERE id = @id";
            commande.Parameters.AddWithValue("@id", id);

            using SqliteDataReader lecteur = commande.ExecuteReader();
            if (!lecteur.Read())
            {
                return null;
            }

            Product produit = new Product();
            produit.Id = Convert.ToInt32(lecteur["id"]);
            produit.Reference = lecteur["reference"].ToString();
            produit.Nom = lecteur["nom"].ToString();
            produit.Description = lecteur["description"].ToString();
            produit.Prix = Convert.ToDecimal(lecteur["prix"]);
            return produit;
        }
    }
}
