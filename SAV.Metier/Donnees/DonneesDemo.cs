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
    ///   Clients (mot de passe Client123!) :
    ///     alice.martin@demo.fr, bruno.petit@demo.fr, chloe.dubois@demo.fr, lucas.bernard@demo.fr
    ///   Personnel SAV (mot de passe Sav123!) :
    ///     sarah.lefevre@demo.fr  administratrice : assigne les tickets
    ///     karim.benali@demo.fr   agent : produits défectueux        (motif "Défectueux")
    ///     julie.moreau@demo.fr   agent : livraison et colis         (motif "Endommagé")
    ///     thomas.garnier@demo.fr agent : erreurs de préparation     (motifs "Mauvais article", "Article manquant")
    ///     ines.lambert@demo.fr   agent : autres demandes            (motif "Autre")
    ///
    /// Les 4 agents couvrent ainsi les 5 motifs possibles d'un ticket.
    /// </summary>
    public static class DonneesDemo
    {
        public const string MotDePasseClient = "Client123!";
        public const string MotDePasseEmploye = "Sav123!";

        public const string EmailAlice = "alice.martin@demo.fr";
        public const string EmailBruno = "bruno.petit@demo.fr";
        public const string EmailChloe = "chloe.dubois@demo.fr";
        public const string EmailLucas = "lucas.bernard@demo.fr";
        public const string EmailSarah = "sarah.lefevre@demo.fr";
        public const string EmailKarim = "karim.benali@demo.fr";
        public const string EmailJulie = "julie.moreau@demo.fr";
        public const string EmailThomas = "thomas.garnier@demo.fr";
        public const string EmailInes = "ines.lambert@demo.fr";

        /// <summary>Nombre d'agents SAV créés (utilisé par les tests).</summary>
        public const int NombreAgents = 4;

        public static void Inserer(SqliteConnection connexion)
        {
            // Une transaction : soit tout est inséré, soit rien (pas de base à moitié remplie).
            using SqliteTransaction transaction = connexion.BeginTransaction();

            // --- Clients ---
            int alice = AjouterUtilisateur(connexion, transaction, "Martin", "Alice", EmailAlice, MotDePasseClient, "Client", null);
            int bruno = AjouterUtilisateur(connexion, transaction, "Petit", "Bruno", EmailBruno, MotDePasseClient, "Client", null);
            int chloe = AjouterUtilisateur(connexion, transaction, "Dubois", "Chloé", EmailChloe, MotDePasseClient, "Client", null);
            int lucas = AjouterUtilisateur(connexion, transaction, "Bernard", "Lucas", EmailLucas, MotDePasseClient, "Client", null);

            // --- Personnel SAV : 1 administratrice + 4 agents (un par type de problème) ---
            AjouterUtilisateur(connexion, transaction, "Lefèvre", "Sarah", EmailSarah, MotDePasseEmploye, "Administrateur", null);
            int karim = AjouterUtilisateur(connexion, transaction, "Benali", "Karim", EmailKarim, MotDePasseEmploye, "AgentSav", "Produits défectueux");
            int julie = AjouterUtilisateur(connexion, transaction, "Moreau", "Julie", EmailJulie, MotDePasseEmploye, "AgentSav", "Livraison et colis");
            int thomas = AjouterUtilisateur(connexion, transaction, "Garnier", "Thomas", EmailThomas, MotDePasseEmploye, "AgentSav", "Erreurs de préparation");
            int ines = AjouterUtilisateur(connexion, transaction, "Lambert", "Inès", EmailInes, MotDePasseEmploye, "AgentSav", "Autres demandes");

            // --- Produits ---
            int casque = AjouterProduit(connexion, transaction, "CAS-001", "Casque Bluetooth", "Casque sans fil à réduction de bruit", 79.90m);
            int cable = AjouterProduit(connexion, transaction, "CAB-002", "Câble USB-C 1 m", "Câble de charge rapide", 9.90m);
            int ecran = AjouterProduit(connexion, transaction, "ECR-003", "Écran 27 pouces", "Écran Full HD 75 Hz", 229.00m);
            int souris = AjouterProduit(connexion, transaction, "SOU-004", "Souris sans fil", "Souris ergonomique", 24.90m);
            int clavier = AjouterProduit(connexion, transaction, "CLA-005", "Clavier mécanique", "Clavier AZERTY rétroéclairé", 89.00m);
            int ssd = AjouterProduit(connexion, transaction, "SSD-006", "Disque SSD 1 To", "SSD NVMe", 99.90m);
            int telephone = AjouterProduit(connexion, transaction, "TEL-007", "Smartphone 128 Go", "Écran 6,5 pouces, double SIM", 349.00m);
            int coque = AjouterProduit(connexion, transaction, "COQ-008", "Coque de protection", "Coque silicone pour Smartphone 128 Go", 19.90m);
            int imprimante = AjouterProduit(connexion, transaction, "IMP-009", "Imprimante jet d'encre", "Imprimante multifonction Wi-Fi", 129.00m);
            int cartouches = AjouterProduit(connexion, transaction, "CRT-010", "Cartouche d'encre noire", "Cartouche XL compatible IMP-009", 24.90m);
            int webcam = AjouterProduit(connexion, transaction, "WEB-011", "Webcam Full HD", "Webcam 1080p avec micro intégré", 59.90m);
            int enceinte = AjouterProduit(connexion, transaction, "ENC-012", "Enceinte Bluetooth", "Enceinte portable étanche", 69.90m);

            // --- Commandes et lignes de commande ---
            int commande1 = AjouterCommande(connexion, transaction, alice, "CMD-2026-0001", new DateTime(2026, 10, 2, 14, 30, 0), "Livrée");
            AjouterLigne(connexion, transaction, commande1, casque, 1, 79.90m);
            int ligneCable = AjouterLigne(connexion, transaction, commande1, cable, 3, 9.90m);

            int commande2 = AjouterCommande(connexion, transaction, alice, "CMD-2026-0002", new DateTime(2026, 11, 15, 9, 12, 0), "Livrée");
            int ligneEcran = AjouterLigne(connexion, transaction, commande2, ecran, 1, 229.00m);
            int ligneSouris = AjouterLigne(connexion, transaction, commande2, souris, 2, 24.90m);

            int commande3 = AjouterCommande(connexion, transaction, bruno, "CMD-2026-0003", new DateTime(2026, 11, 20, 18, 45, 0), "Livrée");
            int ligneClavier = AjouterLigne(connexion, transaction, commande3, clavier, 1, 89.00m);
            int ligneSsd = AjouterLigne(connexion, transaction, commande3, ssd, 2, 99.90m);

            int commande4 = AjouterCommande(connexion, transaction, chloe, "CMD-2026-0004", new DateTime(2026, 11, 5, 11, 0, 0), "Livrée");
            int ligneTelephone = AjouterLigne(connexion, transaction, commande4, telephone, 1, 349.00m);
            int ligneCoque = AjouterLigne(connexion, transaction, commande4, coque, 2, 19.90m);

            int commande5 = AjouterCommande(connexion, transaction, chloe, "CMD-2026-0005", new DateTime(2026, 11, 28, 15, 40, 0), "Livrée");
            AjouterLigne(connexion, transaction, commande5, imprimante, 1, 129.00m);
            int ligneCartouches = AjouterLigne(connexion, transaction, commande5, cartouches, 3, 24.90m);

            int commande6 = AjouterCommande(connexion, transaction, lucas, "CMD-2026-0006", new DateTime(2026, 11, 10, 20, 5, 0), "Livrée");
            int ligneWebcam = AjouterLigne(connexion, transaction, commande6, webcam, 1, 59.90m);
            int ligneEnceinte = AjouterLigne(connexion, transaction, commande6, enceinte, 1, 69.90m);

            // --- Tickets : tous les statuts sont représentés, et 3 tickets attendent d'être assignés ---

            // 1. Alice - câble défectueux - Karim l'a pris en charge (En cours)
            AjouterTicket(connexion, transaction, ligneCable, karim, 1, "Defectueux", "Ouvert", "Echange", "EnCours",
                "Un des trois câbles ne charge plus mon téléphone.",
                new DateTime(2026, 10, 20, 10, 0, 0), new DateTime(2026, 10, 21, 9, 15, 0));

            // 2. Bruno - SSD défectueux - traité de bout en bout par Karim (Fermé)
            AjouterTicket(connexion, transaction, ligneSsd, karim, 1, "Defectueux", "Ouvert", "Echange", "Ferme",
                "Un des deux SSD n'est pas reconnu par mon ordinateur.",
                new DateTime(2026, 11, 22, 8, 30, 0), new DateTime(2026, 12, 2, 17, 0, 0));

            // 3. Chloé - smartphone défectueux - Karim a accepté l'échange (Accepté)
            AjouterTicket(connexion, transaction, ligneTelephone, karim, 1, "Defectueux", "Ouvert", "Echange", "Accepte",
                "L'écran reste noir depuis deux jours, même après une recharge complète.",
                new DateTime(2026, 11, 18, 14, 10, 0), new DateTime(2026, 11, 25, 10, 45, 0));

            // 4. Chloé - mauvaise coque reçue - Thomas a envoyé la bonne (Résolu)
            AjouterTicket(connexion, transaction, ligneCoque, thomas, 1, "MauvaisArticle", "NonOuvert", "Echange", "Resolu",
                "Une des deux coques reçues est prévue pour un autre modèle de téléphone.",
                new DateTime(2026, 11, 8, 9, 0, 0), new DateTime(2026, 11, 20, 16, 30, 0));

            // 5. Lucas - enceinte abîmée - Julie a refusé (dommage dû à une chute) (Refusé)
            AjouterTicket(connexion, transaction, ligneEnceinte, julie, 1, "Endommage", "Endommage", "Remboursement", "Refuse",
                "L'enceinte a une fissure sur le côté et grésille.",
                new DateTime(2026, 11, 26, 19, 0, 0), new DateTime(2026, 12, 1, 11, 20, 0));

            // 6. Lucas - webcam sans micro - Inès analyse la demande (En cours)
            AjouterTicket(connexion, transaction, ligneWebcam, ines, 1, "Autre", "Ouvert", "Remboursement", "EnCours",
                "La webcam ne correspond pas à la description : le micro intégré ne fonctionne avec aucun logiciel.",
                new DateTime(2026, 12, 3, 13, 25, 0), new DateTime(2026, 12, 4, 9, 0, 0));

            // 7. Alice - souris - assignée à Julie, qui ne l'a pas encore commencée (Nouveau)
            AjouterTicket(connexion, transaction, ligneSouris, julie, 1, "Endommage", "NonOuvert", "Echange", "Nouveau",
                "Le boîtier de la souris est arrivé fendu.",
                new DateTime(2026, 12, 6, 10, 30, 0), new DateTime(2026, 12, 7, 8, 45, 0));

            // 8 à 10. Trois tickets NON ASSIGNÉS : l'administratrice choisit l'agent selon le problème.
            AjouterTicket(connexion, transaction, ligneClavier, null, 1, "Endommage", "Endommage", "Remboursement", "Nouveau",
                "Le clavier est arrivé avec deux touches cassées, le carton était abîmé.",
                new DateTime(2026, 11, 24, 16, 20, 0), new DateTime(2026, 11, 24, 16, 20, 0));
            AjouterTicket(connexion, transaction, ligneCartouches, null, 1, "ArticleManquant", "NonOuvert", "Echange", "Nouveau",
                "J'ai commandé 3 cartouches mais il n'y en avait que 2 dans le colis.",
                new DateTime(2026, 12, 5, 18, 0, 0), new DateTime(2026, 12, 5, 18, 0, 0));
            AjouterTicket(connexion, transaction, ligneEcran, null, 1, "Defectueux", "Ouvert", "Remboursement", "Nouveau",
                "Plusieurs pixels restent allumés en blanc au milieu de l'écran.",
                new DateTime(2026, 12, 8, 21, 10, 0), new DateTime(2026, 12, 8, 21, 10, 0));

            transaction.Commit();
        }

        // ---------------------------------------------------------------------------

        private static int AjouterUtilisateur(SqliteConnection connexion, SqliteTransaction transaction,
            string nom, string prenom, string email, string motDePasse, string role, string specialite)
        {
            using SqliteCommand commande = connexion.CreateCommand();
            commande.Transaction = transaction;
            commande.CommandText =
                "INSERT INTO utilisateur (nom, prenom, email, mot_de_passe, role, specialite) " +
                "VALUES (@nom, @prenom, @email, @motDePasse, @role, @specialite) RETURNING id";
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@email", email);
            commande.Parameters.AddWithValue("@motDePasse", HachageMotDePasse.Hacher(motDePasse));
            commande.Parameters.AddWithValue("@role", role);
            commande.Parameters.AddWithValue("@specialite", BaseDeDonnees.ValeurOuNull(specialite));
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
            int idLigne, int? idAgent, int quantite, string motif, string etat, string solution, string statut,
            string description, DateTime dateCreation, DateTime dateModification)
        {
            using SqliteCommand commande = connexion.CreateCommand();
            commande.Transaction = transaction;
            commande.CommandText =
                "INSERT INTO ticket_sav (id_ligne_commande, id_agent, quantite, motif, etat_article, description, " +
                "resolution_souhaitee, statut, date_creation, date_modification) " +
                "VALUES (@idLigne, @idAgent, @quantite, @motif, @etat, @description, @solution, @statut, @dateCreation, @dateModification)";
            commande.Parameters.AddWithValue("@idLigne", idLigne);
            commande.Parameters.AddWithValue("@idAgent", BaseDeDonnees.ValeurOuNull(idAgent));
            commande.Parameters.AddWithValue("@quantite", quantite);
            commande.Parameters.AddWithValue("@motif", motif);
            commande.Parameters.AddWithValue("@etat", etat);
            commande.Parameters.AddWithValue("@description", description);
            commande.Parameters.AddWithValue("@solution", solution);
            commande.Parameters.AddWithValue("@statut", statut);
            commande.Parameters.AddWithValue("@dateCreation", BaseDeDonnees.DateVersTexte(dateCreation));
            commande.Parameters.AddWithValue("@dateModification", BaseDeDonnees.DateVersTexte(dateModification));
            commande.ExecuteNonQuery();
        }
    }
}
