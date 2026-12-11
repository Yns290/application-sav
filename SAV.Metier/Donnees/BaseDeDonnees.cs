using System.Globalization;
using System.Reflection;
using Microsoft.Data.Sqlite;

namespace SAV.Metier.Donnees
{
    /// <summary>
    /// Représente le fichier de base de données SQLite.
    /// Elle sait ouvrir une connexion et créer les tables au premier lancement.
    /// </summary>
    public class BaseDeDonnees
    {
        /// <summary>Format utilisé pour enregistrer les dates en texte dans SQLite.</summary>
        public const string FormatDate = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// Version de la structure de la base. À augmenter à chaque fois que schema.sql change.
        ///   1 = V1   (client / employé SAV)
        ///   2 = V1.1 (client / administrateur / agent SAV + assignation des tickets)
        ///   3 = V1.2 (même structure, mais données de démonstration enrichies :
        ///             on recrée la base pour que les nouvelles données apparaissent)
        /// </summary>
        public const int VersionSchema = 3;

        private readonly string chaineConnexion;

        /// <summary>Chemin complet du fichier .db sur le disque.</summary>
        public string CheminFichier { get; }

        public BaseDeDonnees(string cheminFichier)
        {
            CheminFichier = cheminFichier;

            SqliteConnectionStringBuilder options = new SqliteConnectionStringBuilder();
            options.DataSource = cheminFichier;
            options.ForeignKeys = true;   // SQLite vérifie les clés étrangères
            options.Pooling = false;      // le fichier est libéré dès la fermeture de la connexion
            chaineConnexion = options.ToString();
        }

        /// <summary>
        /// Emplacement par défaut : C:\Users\(utilisateur)\AppData\Local\SAV\sav.db
        /// On n'écrit pas dans "Program Files" car Windows l'interdit aux programmes installés.
        /// </summary>
        public static string CheminParDefaut()
        {
            string dossierAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(dossierAppData, "SAV", "sav.db");
        }

        /// <summary>Ouvre une nouvelle connexion. À utiliser avec "using" pour la refermer automatiquement.</summary>
        public SqliteConnection OuvrirConnexion()
        {
            SqliteConnection connexion = new SqliteConnection(chaineConnexion);
            connexion.Open();
            return connexion;
        }

        /// <summary>
        /// Crée le dossier, les tables (si besoin) et insère les données de démonstration
        /// si la base est vide.
        /// </summary>
        public void Initialiser()
        {
            string dossier = Path.GetDirectoryName(CheminFichier);
            if (!string.IsNullOrEmpty(dossier))
            {
                Directory.CreateDirectory(dossier);
            }

            using SqliteConnection connexion = OuvrirConnexion();

            // Base créée par une ancienne version de l'application : sa structure n'est
            // plus la bonne. Comme elle ne contient que des données de démonstration,
            // on la vide entièrement pour la recréer.
            if (LireVersion(connexion) != VersionSchema)
            {
                SupprimerTables(connexion);
            }

            Executer(connexion, LireScriptSql());
            Executer(connexion, "PRAGMA user_version = " + VersionSchema);

            if (EstVide(connexion))
            {
                DonneesDemo.Inserer(connexion);
            }
        }

        /// <summary>
        /// Lit le numéro de version enregistré dans le fichier SQLite
        /// ("user_version" : un nombre que SQLite garde pour nous, 0 au départ).
        /// </summary>
        private static int LireVersion(SqliteConnection connexion)
        {
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = "PRAGMA user_version";
            return Convert.ToInt32(commande.ExecuteScalar());
        }

        /// <summary>Supprime toutes les tables (les tables "enfants" d'abord, à cause des clés étrangères).</summary>
        private static void SupprimerTables(SqliteConnection connexion)
        {
            Executer(connexion,
                "DROP TABLE IF EXISTS piece_jointe; " +
                "DROP TABLE IF EXISTS message; " +
                "DROP TABLE IF EXISTS ticket_sav; " +
                "DROP TABLE IF EXISTS ligne_commande; " +
                "DROP TABLE IF EXISTS commande; " +
                "DROP TABLE IF EXISTS produit; " +
                "DROP TABLE IF EXISTS utilisateur;");
        }

        private static void Executer(SqliteConnection connexion, string sql)
        {
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = sql;
            commande.ExecuteNonQuery();
        }

        private static bool EstVide(SqliteConnection connexion)
        {
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = "SELECT COUNT(*) FROM utilisateur";
            long nombre = (long)commande.ExecuteScalar();
            return nombre == 0;
        }

        /// <summary>Lit le fichier schema.sql intégré dans la DLL.</summary>
        private static string LireScriptSql()
        {
            Assembly assembly = typeof(BaseDeDonnees).Assembly;
            using Stream flux = assembly.GetManifestResourceStream("schema.sql");
            using StreamReader lecteur = new StreamReader(flux);
            return lecteur.ReadToEnd();
        }

        /// <summary>
        /// Pour un paramètre SQL qui peut être vide : C# utilise "null", la base attend "DBNull.Value".
        /// </summary>
        public static object ValeurOuNull(object valeur)
        {
            return valeur ?? DBNull.Value;
        }

        // ---- Conversion des dates (SQLite n'a pas de vrai type "date") ----

        public static string DateVersTexte(DateTime date)
        {
            return date.ToString(FormatDate, CultureInfo.InvariantCulture);
        }

        public static DateTime TexteVersDate(object valeur)
        {
            return DateTime.ParseExact(valeur.ToString(), FormatDate, CultureInfo.InvariantCulture);
        }
    }
}
