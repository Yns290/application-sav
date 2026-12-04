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

            using (SqliteCommand commande = connexion.CreateCommand())
            {
                commande.CommandText = LireScriptSql();
                commande.ExecuteNonQuery();
            }

            if (EstVide(connexion))
            {
                DonneesDemo.Inserer(connexion);
            }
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
