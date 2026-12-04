using Microsoft.Data.Sqlite;
using SAV.Metier.Modeles;

namespace SAV.Metier.Donnees
{
    /// <summary>
    /// Accès à la table "utilisateur".
    /// Un "Repository" (dépôt) regroupe toutes les requêtes SQL d'une table.
    /// Les méthodes reprennent celles de la classe User du diagramme (find, findByEmail).
    /// </summary>
    public class UserRepository
    {
        private const string Colonnes = "id, nom, prenom, email, mot_de_passe, role";

        private readonly BaseDeDonnees baseDeDonnees;

        public UserRepository(BaseDeDonnees baseDeDonnees)
        {
            this.baseDeDonnees = baseDeDonnees;
        }

        /// <summary>Retourne l'utilisateur, ou null s'il n'existe pas.</summary>
        public User Find(int id)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = "SELECT " + Colonnes + " FROM utilisateur WHERE id = @id";
            commande.Parameters.AddWithValue("@id", id);

            using SqliteDataReader lecteur = commande.ExecuteReader();
            return lecteur.Read() ? Lire(lecteur) : null;
        }

        /// <summary>Retourne l'utilisateur ayant cet e-mail (majuscules ignorées), ou null.</summary>
        public User FindByEmail(string email)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            // @email est un PARAMÈTRE : la valeur est envoyée à part de la requête,
            // ce qui empêche les injections SQL.
            commande.CommandText = "SELECT " + Colonnes + " FROM utilisateur WHERE email = @email";
            commande.Parameters.AddWithValue("@email", email);

            using SqliteDataReader lecteur = commande.ExecuteReader();
            return lecteur.Read() ? Lire(lecteur) : null;
        }

        /// <summary>Transforme la ligne lue en objet User.</summary>
        private static User Lire(SqliteDataReader lecteur)
        {
            User utilisateur = new User();
            utilisateur.Id = Convert.ToInt32(lecteur["id"]);
            utilisateur.Nom = lecteur["nom"].ToString();
            utilisateur.Prenom = lecteur["prenom"].ToString();
            utilisateur.Email = lecteur["email"].ToString();
            utilisateur.MotDePasse = lecteur["mot_de_passe"].ToString();
            utilisateur.Role = Enum.Parse<Role>(lecteur["role"].ToString());
            return utilisateur;
        }
    }
}
