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
        private const string Colonnes = "id, nom, prenom, email, mot_de_passe, role, specialite";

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

        /// <summary>Tous les agents SAV, triés par nom (pour la liste d'assignation).</summary>
        public List<User> FindAgents()
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = "SELECT " + Colonnes + " FROM utilisateur WHERE role = @role ORDER BY nom, prenom";
            commande.Parameters.AddWithValue("@role", Role.AgentSav.ToString());

            List<User> agents = new List<User>();
            using SqliteDataReader lecteur = commande.ExecuteReader();
            while (lecteur.Read())
            {
                agents.Add(Lire(lecteur));
            }
            return agents;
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
            // "as string" : donne null si la colonne est vide (cas des non-agents).
            utilisateur.Specialite = lecteur["specialite"] as string;
            return utilisateur;
        }
    }
}
