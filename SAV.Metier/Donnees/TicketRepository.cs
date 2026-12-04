using Microsoft.Data.Sqlite;
using SAV.Metier.Modeles;

namespace SAV.Metier.Donnees
{
    /// <summary>
    /// Accès à la table "ticket_sav".
    /// Méthodes create, find, findByUser, all et updateStatus du diagramme de classes.
    /// </summary>
    public class TicketRepository
    {
        // Requête commune : le ticket + les informations utiles à l'affichage
        // (produit, commande, client), récupérées par jointures.
        private const string Requete =
            "SELECT t.id, t.id_ligne_commande, t.quantite, t.motif, t.etat_article, t.description, " +
            "       t.resolution_souhaitee, t.statut, t.date_creation, t.date_modification, " +
            "       p.nom AS nom_produit, p.reference AS reference_produit, " +
            "       c.numero AS numero_commande, l.quantite AS quantite_achetee, " +
            "       u.id AS id_client, u.prenom || ' ' || u.nom AS nom_client " +
            "FROM ticket_sav t " +
            "JOIN ligne_commande l ON l.id = t.id_ligne_commande " +
            "JOIN produit p        ON p.id = l.id_produit " +
            "JOIN commande c       ON c.id = l.id_commande " +
            "JOIN utilisateur u    ON u.id = c.id_utilisateur ";

        private readonly BaseDeDonnees baseDeDonnees;

        public TicketRepository(BaseDeDonnees baseDeDonnees)
        {
            this.baseDeDonnees = baseDeDonnees;
        }

        /// <summary>Enregistre un nouveau ticket et retourne son numéro (id).</summary>
        public int Create(SAVTicket ticket)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText =
                "INSERT INTO ticket_sav (id_ligne_commande, quantite, motif, etat_article, description, " +
                "                        resolution_souhaitee, statut, date_creation, date_modification) " +
                "VALUES (@idLigne, @quantite, @motif, @etat, @description, " +
                "        @solution, @statut, @dateCreation, @dateModification) " +
                "RETURNING id";
            commande.Parameters.AddWithValue("@idLigne", ticket.IdLigneCommande);
            commande.Parameters.AddWithValue("@quantite", ticket.Quantite);
            commande.Parameters.AddWithValue("@motif", ticket.Motif.ToString());
            commande.Parameters.AddWithValue("@etat", ticket.EtatArticle.ToString());
            commande.Parameters.AddWithValue("@description", ticket.Description);
            commande.Parameters.AddWithValue("@solution", ticket.ResolutionSouhaitee.ToString());
            commande.Parameters.AddWithValue("@statut", ticket.Statut.ToString());
            commande.Parameters.AddWithValue("@dateCreation", BaseDeDonnees.DateVersTexte(ticket.DateCreation));
            commande.Parameters.AddWithValue("@dateModification", BaseDeDonnees.DateVersTexte(ticket.DateModification));

            return Convert.ToInt32(commande.ExecuteScalar());
        }

        /// <summary>Retourne le ticket, ou null s'il n'existe pas.</summary>
        public SAVTicket Find(int id)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = Requete + "WHERE t.id = @id";
            commande.Parameters.AddWithValue("@id", id);

            using SqliteDataReader lecteur = commande.ExecuteReader();
            return lecteur.Read() ? Lire(lecteur) : null;
        }

        /// <summary>Tickets d'un client (via ses commandes), du plus récent au plus ancien.</summary>
        public List<SAVTicket> FindByUser(int idUtilisateur)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = Requete + "WHERE c.id_utilisateur = @idUtilisateur ORDER BY t.date_creation DESC";
            commande.Parameters.AddWithValue("@idUtilisateur", idUtilisateur);
            return LireListe(commande);
        }

        /// <summary>Tous les tickets (pour le service SAV), du plus récent au plus ancien.</summary>
        public List<SAVTicket> All()
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = Requete + "ORDER BY t.date_creation DESC";
            return LireListe(commande);
        }

        /// <summary>Change le statut et met à jour la date de modification. Vrai si le ticket existe.</summary>
        public bool UpdateStatus(int id, StatutTicket statut)
        {
            using SqliteConnection connexion = baseDeDonnees.OuvrirConnexion();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText =
                "UPDATE ticket_sav SET statut = @statut, date_modification = @date WHERE id = @id";
            commande.Parameters.AddWithValue("@statut", statut.ToString());
            commande.Parameters.AddWithValue("@date", BaseDeDonnees.DateVersTexte(DateTime.Now));
            commande.Parameters.AddWithValue("@id", id);

            int lignesModifiees = commande.ExecuteNonQuery();
            return lignesModifiees > 0;
        }

        // ---------------------------------------------------------------------------

        private static List<SAVTicket> LireListe(SqliteCommand commande)
        {
            List<SAVTicket> tickets = new List<SAVTicket>();
            using SqliteDataReader lecteur = commande.ExecuteReader();
            while (lecteur.Read())
            {
                tickets.Add(Lire(lecteur));
            }
            return tickets;
        }

        private static SAVTicket Lire(SqliteDataReader lecteur)
        {
            SAVTicket ticket = new SAVTicket();
            ticket.Id = Convert.ToInt32(lecteur["id"]);
            ticket.IdLigneCommande = Convert.ToInt32(lecteur["id_ligne_commande"]);
            ticket.Quantite = Convert.ToInt32(lecteur["quantite"]);
            ticket.Motif = Enum.Parse<MotifRetour>(lecteur["motif"].ToString());
            ticket.EtatArticle = Enum.Parse<EtatArticle>(lecteur["etat_article"].ToString());
            ticket.Description = lecteur["description"].ToString();
            ticket.ResolutionSouhaitee = Enum.Parse<SolutionSouhaitee>(lecteur["resolution_souhaitee"].ToString());
            ticket.Statut = Enum.Parse<StatutTicket>(lecteur["statut"].ToString());
            ticket.DateCreation = BaseDeDonnees.TexteVersDate(lecteur["date_creation"]);
            ticket.DateModification = BaseDeDonnees.TexteVersDate(lecteur["date_modification"]);

            ticket.NomProduit = lecteur["nom_produit"].ToString();
            ticket.ReferenceProduit = lecteur["reference_produit"].ToString();
            ticket.NumeroCommande = lecteur["numero_commande"].ToString();
            ticket.QuantiteAchetee = Convert.ToInt32(lecteur["quantite_achetee"]);
            ticket.IdClient = Convert.ToInt32(lecteur["id_client"]);
            ticket.NomClient = lecteur["nom_client"].ToString();
            return ticket;
        }
    }
}
