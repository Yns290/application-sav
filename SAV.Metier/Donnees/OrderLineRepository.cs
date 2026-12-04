using Microsoft.Data.Sqlite;
using SAV.Metier.Modeles;

namespace SAV.Metier.Donnees
{
    /// <summary>
    /// Accès à la table "ligne_commande". Méthodes find et findByOrder du diagramme.
    /// Chaque ligne est lue avec son produit grâce à une jointure (JOIN).
    /// </summary>
    public class OrderLineRepository
    {
        private const string Requete =
            "SELECT l.id, l.id_commande, l.id_produit, l.quantite, l.prix_unitaire, " +
            "       p.reference, p.nom, p.description, p.prix " +
            "FROM ligne_commande l " +
            "JOIN produit p ON p.id = l.id_produit ";

        private readonly BaseDeDonnees baseDeDonnees;

        public OrderLineRepository(BaseDeDonnees baseDeDonnees)
        {
            this.baseDeDonnees = baseDeDonnees;
        }

        /// <summary>Retourne la ligne de commande, ou null si elle n'existe pas.</summary>
        public OrderLine Find(int id)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = Requete + "WHERE l.id = @id";
            commande.Parameters.AddWithValue("@id", id);

            using SqliteDataReader lecteur = commande.ExecuteReader();
            return lecteur.Read() ? Lire(lecteur) : null;
        }

        /// <summary>Lignes (articles) d'une commande.</summary>
        public List<OrderLine> FindByOrder(int idCommande)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = Requete + "WHERE l.id_commande = @idCommande ORDER BY l.id";
            commande.Parameters.AddWithValue("@idCommande", idCommande);

            List<OrderLine> lignes = new List<OrderLine>();
            using SqliteDataReader lecteur = commande.ExecuteReader();
            while (lecteur.Read())
            {
                lignes.Add(Lire(lecteur));
            }
            return lignes;
        }

        private static OrderLine Lire(SqliteDataReader lecteur)
        {
            OrderLine ligne = new OrderLine();
            ligne.Id = Convert.ToInt32(lecteur["id"]);
            ligne.IdCommande = Convert.ToInt32(lecteur["id_commande"]);
            ligne.IdProduit = Convert.ToInt32(lecteur["id_produit"]);
            ligne.Quantite = Convert.ToInt32(lecteur["quantite"]);
            ligne.PrixUnitaire = Convert.ToDecimal(lecteur["prix_unitaire"]);

            ligne.Produit = new Product();
            ligne.Produit.Id = ligne.IdProduit;
            ligne.Produit.Reference = lecteur["reference"].ToString();
            ligne.Produit.Nom = lecteur["nom"].ToString();
            ligne.Produit.Description = lecteur["description"].ToString();
            ligne.Produit.Prix = Convert.ToDecimal(lecteur["prix"]);
            return ligne;
        }
    }
}
