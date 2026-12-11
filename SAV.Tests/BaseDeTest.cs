using SAV.Metier.Donnees;
using SAV.Metier.Modeles;
using SAV.Metier.Services;

namespace SAV.Tests
{
    /// <summary>
    /// Prépare, pour CHAQUE test, une base SQLite neuve (fichier temporaire) avec les
    /// données de démonstration, puis la supprime à la fin du test.
    /// Ainsi les tests ne touchent jamais à la vraie base de l'application.
    /// </summary>
    public abstract class BaseDeTest : IDisposable
    {
        protected readonly BaseDeDonnees Bdd;
        protected readonly AuthService Auth;
        protected readonly CommandeService Commandes;
        protected readonly TicketService Tickets;

        protected readonly User Alice;   // cliente
        protected readonly User Bruno;   // client
        protected readonly User Sarah;   // administratrice SAV
        protected readonly User Karim;   // agent SAV
        protected readonly User Julie;   // agent SAV

        protected BaseDeTest()
        {
            string chemin = Path.Combine(Path.GetTempPath(), "sav_test_" + Guid.NewGuid() + ".db");
            Bdd = new BaseDeDonnees(chemin);
            Bdd.Initialiser();

            UserRepository utilisateurs = new UserRepository(Bdd);
            OrderRepository commandes = new OrderRepository(Bdd);
            OrderLineRepository lignes = new OrderLineRepository(Bdd);
            TicketRepository tickets = new TicketRepository(Bdd);

            Auth = new AuthService(utilisateurs);
            Commandes = new CommandeService(commandes, lignes);
            Tickets = new TicketService(tickets, lignes, commandes, utilisateurs);

            Alice = utilisateurs.FindByEmail(DonneesDemo.EmailAlice);
            Bruno = utilisateurs.FindByEmail(DonneesDemo.EmailBruno);
            Sarah = utilisateurs.FindByEmail(DonneesDemo.EmailSarah);
            Karim = utilisateurs.FindByEmail(DonneesDemo.EmailKarim);
            Julie = utilisateurs.FindByEmail(DonneesDemo.EmailJulie);
        }

        /// <summary>Première ligne de la première commande du client.</summary>
        protected OrderLine UneLigneDe(User client)
        {
            Order commande = Commandes.ConsulterCommandes(client)[0];
            return Commandes.ConsulterLignes(client, commande.Id)[0];
        }

        /// <summary>Crée un ticket valide pour le client et retourne son numéro.</summary>
        protected int CreerTicketValide(User client)
        {
            OrderLine ligne = UneLigneDe(client);
            return Tickets.CreerTicket(client, ligne.Id, 1, MotifRetour.Defectueux, EtatArticle.Ouvert,
                SolutionSouhaitee.Echange, "Ne fonctionne pas.");
        }

        /// <summary>Crée un ticket valide pour le client, que l'administratrice assigne à l'agent.</summary>
        protected int CreerTicketAssigne(User client, User agent)
        {
            int id = CreerTicketValide(client);
            Tickets.AssignerTicket(Sarah, id, agent.Id);
            return id;
        }

        public void Dispose()
        {
            File.Delete(Bdd.CheminFichier);
        }
    }
}
