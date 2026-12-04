using Microsoft.Data.Sqlite;
using SAV.Metier.Services;

namespace SAV.Metier.Donnees
{
    /// <summary>
    /// Données de démonstration insérées au premier lancement (base vide).
    /// L'application ne gère ni la création de comptes, ni les commandes, ni les produits :
    /// ces données servent de "contexte" pour le SAV (voir le cahier des charges, partie 3).
    ///
    /// Comptes de démonstration (aussi listés dans le README) :
    ///   alice.martin@demo.fr   / Client123!  (client)
    ///   bruno.petit@demo.fr    / Client123!  (client)
    ///   sarah.lefevre@demo.fr  / Sav123!     (employée SAV)
    /// </summary>
    public static class DonneesDemo
    {
        public const string MotDePasseClient = "Client123!";
        public const string MotDePasseEmploye = "Sav123!";

        public const string EmailAlice = "alice.martin@demo.fr";
        public const string EmailBruno = "bruno.petit@demo.fr";
        public const string EmailSarah = "sarah.lefevre@demo.fr";

        public static void Inserer(SqliteConnection connexion)
        {
            // Une transaction : soit tout est inséré, soit rien (pas de base à moitié remplie).
            using SqliteTransaction transaction = connexion.BeginTransaction();

            // --- Utilisateurs ---
            int alice = AjouterUtilisateur(connexion, transaction, "Martin", "Alice", EmailAlice, MotDePasseClient, "Client");
            int bruno = AjouterUtilisateur(connexion, transaction, "Petit", "Bruno", EmailBruno, MotDePasseClient, "Client");
            AjouterUtilisateur(connexion, transaction, "Lefèvre", "Sarah", EmailSarah, MotDePasseEmploye, "EmployeSav");

            // --- Produits ---
            int casque = AjouterProduit(connexion, transaction, "CAS-001", "Casque Bluetooth", "Casque sans fil à réduction de bruit", 79.90m);
            int cable = AjouterProduit(connexion, transaction, "CAB-002", "Câble USB-C 1 m", "Câble de charge rapide", 9.90m);
            int ecran = AjouterProduit(connexion, transaction, "ECR-003", "Écran 27 pouces", "Écran Full HD 75 Hz", 229.00m);
            int souris = AjouterProduit(connexion, transaction, "SOU-004", "Souris sans fil", "Souris ergonomique", 24.90m);
            int clavier = AjouterProduit(connexion, transaction, "CLA-005", "Clavier mécanique", "Clavier AZERTY rétroéclairé", 89.00m);
            int ssd = AjouterProduit(connexion, transaction, "SSD-006", "Disque SSD 1 To", "SSD NVMe", 99.90m);

            // --- Commandes et lignes de commande ---
            int commande1 = AjouterCommande(connexion, transaction, alice, "CMD-2026-0001", new DateTime(2026, 10, 2, 14, 30, 0), "Livrée");
            AjouterLigne(connexion, transaction, commande1, casque, 1, 79.90m);
            int ligneCable = AjouterLigne(connexion, transaction, commande1, cable, 3, 9.90m);

            int commande2 = AjouterCommande(connexion, transaction, alice, "CMD-2026-0002", new DateTime(2026, 11, 15, 9, 12, 0), "Livrée");
            AjouterLigne(connexion, transaction, commande2, ecran, 1, 229.00m);
            AjouterLigne(connexion, transaction, commande2, souris, 2, 24.90m);

            int commande3 = AjouterCommande(connexion, transaction, bruno, "CMD-2026-0003", new DateTime(2026, 11, 20, 18, 45, 0), "Livrée");
            int ligneClavier = AjouterLigne(connexion, transaction, commande3, clavier, 1, 89.00m);
            AjouterLigne(connexion, transaction, commande3, ssd, 2, 99.90m);

            // --- Deux tickets déjà existants, pour que l'employé SAV ait quelque chose à traiter ---
            AjouterTicket(connexion, transaction, ligneCable, 1, "Defectueux", "Ouvert", "Echange", "EnCours",
                "Un des trois câbles ne charge plus mon téléphone.", new DateTime(2026, 10, 20, 10, 0, 0));
            AjouterTicket(connexion, transaction, ligneClavier, 1, "Endommage", "Endommage", "Remboursement", "Nouveau",
                "Le clavier est arrivé avec deux touches cassées, le carton était abîmé.", new DateTime(2026, 11, 24, 16, 20, 0));

            transaction.Commit();
        }

        // ---------------------------------------------------------------------------

        private static int AjouterUtilisateur(SqliteConnection connexion, SqliteTransaction transaction,
            string nom, string prenom, string email, string motDePasse, string role)
        {
            using SqliteCommand commande = connexion.CreateCommand();
            commande.Transaction = transaction;
            commande.CommandText =
                "INSERT INTO utilisateur (nom, prenom, email, mot_de_passe, role) " +
                "VALUES (@nom, @prenom, @email, @motDePasse, @role) RETURNING id";
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@email", email);
            commande.Parameters.AddWithValue("@motDePasse", HachageMotDePasse.Hacher(motDePasse));
            commande.Parameters.AddWithValue("@role", role);
            return Convert.ToInt32(commande.ExecuteScalar());
        }

        private static int AjouterProduit(SqliteConnection connexion, SqliteTransaction transaction,
            string reference, string nom, string description, decimal prix)
        {
            using SqliteCommand commande = connexion.CreateCommand();
            commande.Transaction = transaction;
            commande.CommandText =
                "INSERT INTO produit (reference, nom, description, prix) " +
                "VALUES (@reference, @nom, @description, @prix) RETURNING id";
            commande.Parameters.AddWithValue("@reference", reference);
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@description", description);
            commande.Parameters.AddWithValue("@prix", prix);
            return Convert.ToInt32(commande.ExecuteScalar());
        }

        private static int AjouterCommande(SqliteConnection connexion, SqliteTransaction transaction,
            int idClient, string numero, DateTime date, string statut)
        {
            using SqliteCommand commande = connexion.CreateCommand();
            commande.Transaction = transaction;
            commande.CommandText =
                "INSERT INTO commande (id_utilisateur, numero, date_commande, statut) " +
                "VALUES (@idClient, @numero, @date, @statut) RETURNING id";
            commande.Parameters.AddWithValue("@idClient", idClient);
            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@date", BaseDeDonnees.DateVersTexte(date));
            commande.Parameters.AddWithValue("@statut", statut);
            return Convert.ToInt32(commande.ExecuteScalar());
        }

        private static int AjouterLigne(SqliteConnection connexion, SqliteTransaction transaction,
            int idCommande, int idProduit, int quantite, decimal prixUnitaire)
        {
            using SqliteCommand commande = connexion.CreateCommand();
            commande.Transaction = transaction;
            commande.CommandText =
                "INSERT INTO ligne_commande (id_commande, id_produit, quantite, prix_unitaire) " +
                "VALUES (@idCommande, @idProduit, @quantite, @prix) RETURNING id";
            commande.Parameters.AddWithValue("@idCommande", idCommande);
            commande.Parameters.AddWithValue("@idProduit", idProduit);
            commande.Parameters.AddWithValue("@quantite", quantite);
            commande.Parameters.AddWithValue("@prix", prixUnitaire);
            return Convert.ToInt32(commande.ExecuteScalar());
        }

        private static void AjouterTicket(SqliteConnection connexion, SqliteTransaction transaction,
            int idLigne, int quantite, string motif, string etat, string solution, string statut,
            string description, DateTime date)
        {
            using SqliteCommand commande = connexion.CreateCommand();
            commande.Transaction = transaction;
            commande.CommandText =
                "INSERT INTO ticket_sav (id_ligne_commande, quantite, motif, etat_article, description, " +
                "resolution_souhaitee, statut, date_creation, date_modification) " +
                "VALUES (@idLigne, @quantite, @motif, @etat, @description, @solution, @statut, @date, @date)";
            commande.Parameters.AddWithValue("@idLigne", idLigne);
            commande.Parameters.AddWithValue("@quantite", quantite);
            commande.Parameters.AddWithValue("@motif", motif);
            commande.Parameters.AddWithValue("@etat", etat);
            commande.Parameters.AddWithValue("@description", description);
            commande.Parameters.AddWithValue("@solution", solution);
            commande.Parameters.AddWithValue("@statut", statut);
            commande.Parameters.AddWithValue("@date", BaseDeDonnees.DateVersTexte(date));
            commande.ExecuteNonQuery();
        }
    }
}
