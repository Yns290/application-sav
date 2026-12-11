using Microsoft.Data.Sqlite;
using SAV.Metier.Donnees;
using SAV.Metier.Modeles;

namespace SAV.Tests
{
    /// <summary>Tests de la création / mise à jour du fichier de base de données.</summary>
    public class BaseDeDonneesTests : BaseDeTest
    {
        [Fact]
        public void Relancer_l_application_ne_supprime_pas_les_tickets()
        {
            int id = CreerTicketValide(Alice);

            // Comme si on fermait puis rouvrait l'application avec le même fichier.
            new BaseDeDonnees(Bdd.CheminFichier).Initialiser();

            Assert.Equal(id, Tickets.ConsulterTicket(Alice, id).Id);
        }

        [Fact]
        public void Une_base_d_une_ancienne_version_est_recreee()
        {
            // On simule une base créée par la V1 (version de schéma 1).
            using (SqliteConnection connexion = Bdd.OuvrirConnexion())
            using (SqliteCommand commande = connexion.CreateCommand())
            {
                commande.CommandText = "PRAGMA user_version = 1";
                commande.ExecuteNonQuery();
            }
            int ticketAvant = CreerTicketValide(Alice);

            new BaseDeDonnees(Bdd.CheminFichier).Initialiser();

            // La base a été recréée : le ticket ajouté a disparu, les agents de démo existent.
            Assert.Throws<SAV.Metier.Services.RegleMetierException>(() => Tickets.ConsulterTicket(Alice, ticketAvant));
            Assert.Equal(DonneesDemo.NombreAgents, Tickets.ListerAgents(Sarah).Count);
        }
    }
}
