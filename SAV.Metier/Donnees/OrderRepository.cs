using Microsoft.Data.Sqlite;
using SAV.Metier.Modeles;

namespace SAV.Metier.Donnees
{
    /// <summary>Accès à la table "commande". Méthodes find et findByUser du diagramme.</summary>
    public class OrderRepository
    {
        private const string Colonnes = "id, id_utilisateur, numero, date_commande, statut";

        private readonly BaseDeDonnees baseDeDonnees;

        public OrderRepository(BaseDeDonnees baseDeDonnees)
        {
            this.baseDeDonnees = baseDeDonnees;
        }

        /// <summary>Retourne la commande, ou null si elle n'existe pas.</summary>
        public Order Find(int id)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = "SELECT " + Colonnes + " FROM commande WHERE id = @id";
            commande.Parameters.AddWithValue("@id", id);

            using SqliteDataReader lecteur = commande.ExecuteReader();
            return lecteur.Read() ? Lire(lecteur) : null;
        }

        /// <summary>Commandes d'un client, de la plus récente à la plus ancienne.</summary>
        public List<Order> FindByUser(int idUtilisateur)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText =
                "SELECT " + Colonnes + " FROM commande " +
                "WHERE id_utilisateur = @idUtilisateur " +
                "ORDER BY date_commande DESC";
            commande.Parameters.AddWithValue("@idUtilisateur", idUtilisateur);

            List<Order> commandes = new List<Order>();
            using SqliteDataReader lecteur = commande.ExecuteReader();
            while (lecteur.Read())
            {
                commandes.Add(Lire(lecteur));
            }
            return commandes;
        }

        private static Order Lire(SqliteDataReader lecteur)
        {
            Order commande = new Order();
            commande.Id = Convert.ToInt32(lecteur["id"]);
            commande.IdUtilisateur = Convert.ToInt32(lecteur["id_utilisateur"]);
            commande.Numero = lecteur["numero"].ToString();
            commande.DateCommande = BaseDeDonnees.TexteVersDate(lecteur["date_commande"]);
            commande.Statut = lecteur["statut"].ToString();
            return commande;
        }
    }
}
